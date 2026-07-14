using System;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Interaction
{
    [DisallowMultipleComponent]
    public sealed class HapaPhoneDeckBridge : MonoBehaviour
    {
        private const string DefaultCommandFilePath = "/tmp/hapa_phone_deck_command.json";
        private const string DefaultStatusFilePath = "/tmp/hapa_phone_deck_bridge_status.json";

        [SerializeField] private HapaInputRouter inputRouter;
        [SerializeField] private string commandFilePath = DefaultCommandFilePath;
        [SerializeField] private string statusFilePath = DefaultStatusFilePath;
        [SerializeField] private float pollIntervalSeconds = 0.35f;
        [SerializeField] private bool ignoreExistingCommandOnAwake = true;

        private DateTime lastProcessedWriteUtc = DateTime.MinValue;
        private float nextPollAt;

        public string CommandFilePath => commandFilePath;
        public string StatusFilePath => statusFilePath;
        public bool LastCommandAccepted { get; private set; }
        public string LastCommandJson { get; private set; }
        public string LastStatusSummary { get; private set; } = "standby";

        private void Awake()
        {
            ResolveReferences();
            MarkExistingCommandAsProcessed();
        }

        private void Update()
        {
            if (Time.unscaledTime < nextPollAt)
            {
                return;
            }

            nextPollAt = Time.unscaledTime + Mathf.Max(0.05f, pollIntervalSeconds);
            ProcessPendingCommandNow();
        }

        public void Configure(HapaInputRouter router)
        {
            inputRouter = router != null ? router : inputRouter;
            ResolveReferences();
        }

        public bool ProcessPendingCommandNow()
        {
            ResolveReferences();

            if (string.IsNullOrWhiteSpace(commandFilePath) || !File.Exists(commandFilePath))
            {
                return false;
            }

            var writeUtc = File.GetLastWriteTimeUtc(commandFilePath);
            if (writeUtc <= lastProcessedWriteUtc)
            {
                return LastCommandAccepted;
            }

            var json = File.ReadAllText(commandFilePath);
            lastProcessedWriteUtc = writeUtc;
            LastCommandJson = json;
            if (inputRouter == null)
            {
                LastCommandAccepted = false;
                LastStatusSummary = "rejected phone command: missing input router";
                WriteStatus(writeUtc, LastCommandAccepted, LastStatusSummary, json);
                return false;
            }

            LastCommandAccepted = inputRouter.SubmitJsonCommand(json);
            LastStatusSummary = LastCommandAccepted ? "accepted phone command" : "rejected phone command";
            WriteStatus(writeUtc, LastCommandAccepted, LastStatusSummary, json);
            return LastCommandAccepted;
        }

        private void ResolveReferences()
        {
            inputRouter ??= FindAnyObjectByType<HapaInputRouter>();
        }

        private void MarkExistingCommandAsProcessed()
        {
            if (!ignoreExistingCommandOnAwake ||
                string.IsNullOrWhiteSpace(commandFilePath) ||
                !File.Exists(commandFilePath))
            {
                return;
            }

            lastProcessedWriteUtc = File.GetLastWriteTimeUtc(commandFilePath);
            LastStatusSummary = "ignoring pre-existing phone command";
        }

        private void WriteStatus(DateTime observedWriteUtc, bool accepted, string summary, string commandJson)
        {
            if (string.IsNullOrWhiteSpace(statusFilePath))
            {
                return;
            }

            try
            {
                var safeSummary = Escape(summary);
                var safeCommand = Escape(commandJson);
                var payload = "{\n" +
                              "  \"accepted\": " + (accepted ? "true" : "false") + ",\n" +
                              "  \"observedCommandWriteUtc\": \"" + observedWriteUtc.ToString("O") + "\",\n" +
                              "  \"processedAtUtc\": \"" + DateTime.UtcNow.ToString("O") + "\",\n" +
                              "  \"source\": \"HapaPhoneDeckBridge\",\n" +
                              "  \"summary\": \"" + safeSummary + "\",\n" +
                              "  \"commandJson\": \"" + safeCommand + "\"\n" +
                              "}\n";
                File.WriteAllText(statusFilePath, payload);
            }
            catch (IOException exception)
            {
                Debug.LogWarning("HapaPhoneDeckBridge could not write status: " + exception.Message, this);
            }
            catch (UnauthorizedAccessException exception)
            {
                Debug.LogWarning("HapaPhoneDeckBridge could not write status: " + exception.Message, this);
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
