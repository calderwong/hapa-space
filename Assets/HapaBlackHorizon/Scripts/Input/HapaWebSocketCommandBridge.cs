using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace HapaBlackHorizon.Interaction
{
    [DisallowMultipleComponent]
    public sealed class HapaWebSocketCommandBridge : MonoBehaviour
    {
        private const string DefaultWebSocketUrl = "ws://127.0.0.1:5192/ws/unity";
        private const string DefaultStatusFilePath = "/tmp/hapa_websocket_bridge_status.json";

        [SerializeField] private HapaInputRouter inputRouter;
        [SerializeField] private string webSocketUrl = DefaultWebSocketUrl;
        [SerializeField] private string statusFilePath = DefaultStatusFilePath;
        [SerializeField] private bool connectOnEnable = true;
        [SerializeField] private float reconnectDelaySeconds = 2.5f;
        [SerializeField] private int maxMessagesPerFrame = 6;

        private readonly Queue<string> pendingMessages = new Queue<string>();
        private readonly object queueLock = new object();

        private CancellationTokenSource cancellation;
        private ClientWebSocket socket;
        private Task receiveTask;
        private SynchronizationContext unityContext;

        public bool IsConnected { get; private set; }
        public bool LastCommandAccepted { get; private set; }
        public string LastCommandJson { get; private set; }
        public string LastStatusSummary { get; private set; } = "standby";
        public int ReceivedMessageCount { get; private set; }
        public int PendingMessageCount
        {
            get
            {
                lock (queueLock)
                {
                    return pendingMessages.Count;
                }
            }
        }
        public int UpdateTickCount { get; private set; }
        public string LastReceivedAtUtc { get; private set; }
        public string WebSocketUrl => webSocketUrl;

        private void OnEnable()
        {
            unityContext = SynchronizationContext.Current;
            ResolveReferences();
            if (connectOnEnable)
            {
                StartBridge();
            }
        }

        private void OnDisable()
        {
            StopBridge();
        }

        private void Update()
        {
            UpdateTickCount++;
            var processed = 0;
            while (processed < Mathf.Max(1, maxMessagesPerFrame))
            {
                string json = null;
                lock (queueLock)
                {
                    if (pendingMessages.Count > 0)
                    {
                        json = pendingMessages.Dequeue();
                    }
                }

                if (string.IsNullOrWhiteSpace(json))
                {
                    break;
                }

                ProcessCommandJsonNow(json);
                processed++;
            }
        }

        public void Configure(HapaInputRouter router)
        {
            inputRouter = router != null ? router : inputRouter;
            ResolveReferences();
        }

        public void StartBridge()
        {
            if (receiveTask != null && !receiveTask.IsCompleted)
            {
                return;
            }

            cancellation = new CancellationTokenSource();
            receiveTask = RunClientLoop(cancellation.Token);
        }

        public void StopBridge()
        {
            try
            {
                cancellation?.Cancel();
                socket?.Abort();
                socket?.Dispose();
            }
            catch (ObjectDisposedException)
            {
                // Already disposed during a domain reload or Play Mode stop.
            }
            finally
            {
                IsConnected = false;
                socket = null;
                cancellation = null;
            }
        }

        public bool ProcessCommandJsonNow(string json)
        {
            ResolveReferences();
            LastCommandJson = json;
            LastCommandAccepted = inputRouter != null && inputRouter.SubmitWebSocketJsonCommand(json);
            LastStatusSummary = LastCommandAccepted ? "accepted websocket command" : "rejected websocket command";
            WriteStatus(LastCommandAccepted, LastStatusSummary, json);
            _ = SendAckAsync(LastCommandAccepted, LastStatusSummary, ExtractCommandId(json), CancellationToken.None);
            return LastCommandAccepted;
        }

        private async Task RunClientLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    socket = new ClientWebSocket();
                    await socket.ConnectAsync(new Uri(webSocketUrl), token);
                    IsConnected = true;
                    LastStatusSummary = "connected websocket bridge";
                    await SendStringAsync("{\"type\":\"hello\",\"role\":\"unity\"}", token);
                    await ReceiveLoop(socket, token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception exception)
                {
                    IsConnected = false;
                    LastStatusSummary = "websocket disconnected: " + exception.GetType().Name;
                    Debug.LogWarning("HapaWebSocketCommandBridge disconnected: " + exception.Message, this);
                }
                finally
                {
                    IsConnected = false;
                    socket?.Dispose();
                    socket = null;
                }

                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(Mathf.Max(0.5f, reconnectDelaySeconds)), token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        private async Task ReceiveLoop(ClientWebSocket activeSocket, CancellationToken token)
        {
            var buffer = new byte[8192];
            while (!token.IsCancellationRequested && activeSocket.State == WebSocketState.Open)
            {
                var builder = new StringBuilder();
                WebSocketReceiveResult result;
                do
                {
                    result = await activeSocket.ReceiveAsync(new ArraySegment<byte>(buffer), token);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        return;
                    }

                    builder.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));
                }
                while (!result.EndOfMessage);

                var message = builder.ToString();
                if (string.IsNullOrWhiteSpace(message) || message.Contains("\"type\":\"bridge_status\""))
                {
                    continue;
                }

                DispatchMessage(message);
            }
        }

        private void DispatchMessage(string message)
        {
            ReceivedMessageCount++;
            LastReceivedAtUtc = DateTime.UtcNow.ToString("O");

            if (unityContext != null)
            {
                LastStatusSummary = "dispatching websocket command";
                unityContext.Post(_ => ProcessCommandJsonNow(message), null);
                return;
            }

            lock (queueLock)
            {
                pendingMessages.Enqueue(message);
            }

            LastStatusSummary = "queued websocket command";
        }

        private async Task SendAckAsync(bool accepted, string summary, string commandId, CancellationToken token)
        {
            var payload = "{\n" +
                          "  \"type\": \"unity_ack\",\n" +
                          "  \"accepted\": " + (accepted ? "true" : "false") + ",\n" +
                          "  \"commandId\": \"" + Escape(commandId) + "\",\n" +
                          "  \"summary\": \"" + Escape(summary) + "\"\n" +
                          "}";
            try
            {
                await SendStringAsync(payload, token);
            }
            catch (Exception exception) when (exception is InvalidOperationException || exception is ObjectDisposedException || exception is WebSocketException)
            {
                Debug.LogWarning("HapaWebSocketCommandBridge could not send ack: " + exception.Message, this);
            }
        }

        private async Task SendStringAsync(string payload, CancellationToken token)
        {
            var activeSocket = socket;
            if (activeSocket == null || activeSocket.State != WebSocketState.Open)
            {
                return;
            }

            var bytes = Encoding.UTF8.GetBytes(payload);
            await activeSocket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, token);
        }

        private void ResolveReferences()
        {
            inputRouter ??= FindAnyObjectByType<HapaInputRouter>();
        }

        private void WriteStatus(bool accepted, string summary, string commandJson)
        {
            if (string.IsNullOrWhiteSpace(statusFilePath))
            {
                return;
            }

            try
            {
                var payload = "{\n" +
                              "  \"accepted\": " + (accepted ? "true" : "false") + ",\n" +
                              "  \"processedAtUtc\": \"" + DateTime.UtcNow.ToString("O") + "\",\n" +
                              "  \"source\": \"HapaWebSocketCommandBridge\",\n" +
                              "  \"summary\": \"" + Escape(summary) + "\",\n" +
                              "  \"commandJson\": \"" + Escape(commandJson) + "\"\n" +
                              "}\n";
                System.IO.File.WriteAllText(statusFilePath, payload);
            }
            catch (Exception exception) when (exception is System.IO.IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogWarning("HapaWebSocketCommandBridge could not write status: " + exception.Message, this);
            }
        }

        private static string ExtractCommandId(string json)
        {
            try
            {
                var envelope = JsonUtility.FromJson<HapaPhoneCommandEnvelope>(json);
                return envelope?.commandId ?? string.Empty;
            }
            catch (ArgumentException)
            {
                return string.Empty;
            }
        }

        private static string Escape(string value)
        {
            return (value ?? string.Empty)
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r");
        }
    }
}
