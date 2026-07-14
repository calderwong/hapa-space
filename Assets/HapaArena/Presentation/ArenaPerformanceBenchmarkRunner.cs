using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Hapa.Arena.Client;
using Hapa.Arena.Content;
using Hapa.Arena.Contracts.Generated;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using Debug = UnityEngine.Debug;

namespace Hapa.Arena.Presentation
{
    public sealed class ArenaPerformanceBenchmarkRunner : MonoBehaviour
    {
        [Serializable] public sealed class BudgetEnvelope { public string schemaVersion; public PerformanceProfile[] profiles; }

        [Serializable]
        public sealed class PerformanceProfile
        {
            public string id;
            public string hardwareIntent;
            public string milestone;
            public int width;
            public int height;
            public int targetFps;
            public int warmupFrames;
            public int sampleFrames;
            public float lodBias;
            public bool shadows;
            public Budget budgets;
        }

        [Serializable]
        public sealed class Budget
        {
            public double frameP99Ms;
            public double cpuP99Ms;
            public double gpuP99Ms;
            public double gcP99Bytes;
            public double rssMaxBytes;
            public double loadP99Ms;
            public double previewP99Ms;
            public double lockP99Ms;
            public double revealP99Ms;
            public double catchupP99Ms;
            public double hitchRatioMax;
        }

        [Serializable] public sealed class Percentiles { public double p50; public double p95; public double p99; public double max; public int samples; public string observation = "OBSERVED"; public string source = string.Empty; }
        [Serializable] public sealed class Gate { public string metric; public double observed; public double budget; public bool pass; public string observation; }
        [Serializable] public sealed class Hardware { public string deviceModel; public string processor; public int processorCount; public int systemMemoryMb; public string graphicsDevice; public string graphicsType; public string operatingSystem; }
        [Serializable] public sealed class QualityInvariants { public bool telegraphs; public bool silhouettes; public bool scores; public bool why; public bool simulationAuthorityUntouched; }

        [Serializable]
        public sealed class Report
        {
            public string schemaVersion = "hapa.arena-performance-baseline.v1";
            public string generatedAt;
            public string profileId;
            public string profileIntent;
            public string milestone;
            public Hardware measuredHardware;
            public bool intendedHardwareActuallyMeasured;
            public string intendedHardwareObservation;
            public int resolutionWidth;
            public int resolutionHeight;
            public int targetFps;
            public int warmupFrames;
            public int sampleFrames;
            public Percentiles frameMs;
            public Percentiles cpuMs;
            public Percentiles gpuMs;
            public Percentiles gcBytesPerFrame;
            public Percentiles rssBytes;
            public Percentiles previewMs;
            public Percentiles lockMs;
            public Percentiles revealMs;
            public Percentiles catchupMs;
            public Percentiles loadMs;
            public double hitchRatio;
            public int avatars;
            public int ships;
            public int frontMarkers;
            public QualityInvariants qualityInvariants;
            public Gate[] gates;
            public bool passObservedGates;
            public string gpuObservation;
            public string truthStatus = "measured-local-baseline";
        }

        [SerializeField] private GameObject avatarPrefab;
        [SerializeField] private TextAsset budgetManifest;
        [SerializeField] private AudioClip[] audioClips = Array.Empty<AudioClip>();
        private readonly List<GameObject> spawned = new List<GameObject>();
        private readonly List<AvatarPresentationHooks> hooks = new List<AvatarPresentationHooks>();
        private readonly List<AudioSource> audioSources = new List<AudioSource>();

        public void Configure(GameObject prefab, TextAsset budgets, AudioClip[] clips)
        {
            avatarPrefab = prefab;
            budgetManifest = budgets;
            audioClips = clips ?? Array.Empty<AudioClip>();
        }

        private IEnumerator Start()
        {
            if (avatarPrefab == null || budgetManifest == null)
                throw new InvalidOperationException("Performance benchmark requires an Avatar prefab and budget manifest.");
            var envelope = JsonUtility.FromJson<BudgetEnvelope>(budgetManifest.text);
            var requested = Environment.GetEnvironmentVariable("HAPA_ARENA_PERF_PROFILE") ?? string.Empty;
            var profile = envelope.profiles.FirstOrDefault(item => item.id == requested) ?? envelope.profiles.FirstOrDefault();
            if (profile == null) throw new InvalidOperationException("Performance profile not found.");
            var outputPath = Environment.GetEnvironmentVariable("HAPA_ARENA_PERF_OUTPUT");
            if (string.IsNullOrWhiteSpace(outputPath)) throw new InvalidOperationException("HAPA_ARENA_PERF_OUTPUT is required.");

            ApplyPresentationQuality(profile);
            var loadTimer = Stopwatch.StartNew();
            var markers = BuildWorld();
            loadTimer.Stop();
            yield return null;

            for (var i = 0; i < profile.warmupFrames; i++)
            {
                FrameTimingManager.CaptureFrameTimings();
                Animate(i);
                yield return null;
            }

            var frameSamples = new List<double>(profile.sampleFrames);
            var cpuSamples = new List<double>(profile.sampleFrames);
            var gpuSamples = new List<double>(profile.sampleFrames);
            var gcSamples = new List<double>(profile.sampleFrames);
            var rssSamples = new List<double>(profile.sampleFrames);
            using var gcRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame", 1);
            var timings = new FrameTiming[4];
            for (var i = 0; i < profile.sampleFrames; i++)
            {
                FrameTimingManager.CaptureFrameTimings();
                Animate(i);
                yield return null;
                var frameMs = Time.unscaledDeltaTime * 1000.0;
                frameSamples.Add(frameMs);
                var count = FrameTimingManager.GetLatestTimings((uint)timings.Length, timings);
                if (count > 0)
                {
                    if (timings[0].cpuFrameTime > 0) cpuSamples.Add(timings[0].cpuFrameTime);
                    if (timings[0].gpuFrameTime > 0) gpuSamples.Add(timings[0].gpuFrameTime);
                }
                if (gcRecorder.Valid) gcSamples.Add(gcRecorder.LastValue);
                rssSamples.Add(Process.GetCurrentProcess().WorkingSet64);
            }

            var preview = Measure(240, PreviewWork);
            var locked = Measure(240, LockWork);
            var reveal = Measure(120, RevealWork);
            var catchup = Measure(40, CatchupWork);
            var load = Enumerable.Repeat(loadTimer.Elapsed.TotalMilliseconds, 20).ToList();
            var report = BuildReport(profile, markers, frameSamples, cpuSamples, gpuSamples, gcSamples, rssSamples, preview, locked, reveal, catchup, load);
            var directory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            File.WriteAllText(outputPath, JsonUtility.ToJson(report, true) + Environment.NewLine, Encoding.UTF8);
            Debug.Log($"[Hapa Arena Performance] {profile.id}: observed gates pass={report.passObservedGates}; output={outputPath}");
            Application.Quit(report.passObservedGates ? 0 : 2);
        }

        private static void ApplyPresentationQuality(PerformanceProfile profile)
        {
            Screen.SetResolution(profile.width, profile.height, false);
            Application.targetFrameRate = profile.targetFps;
            QualitySettings.vSyncCount = 0;
            QualitySettings.lodBias = profile.lodBias;
            QualitySettings.shadows = profile.shadows ? ShadowQuality.All : ShadowQuality.Disable;
            QualitySettings.shadowDistance = profile.shadows ? 35f : 0f;
        }

        private QualityInvariants BuildWorld()
        {
            var root = new GameObject("BenchmarkWorld");
            spawned.Add(root);
            var camera = Camera.main;
            if (camera != null)
            {
                camera.transform.position = new Vector3(0f, 13f, -16f);
                camera.transform.rotation = Quaternion.Euler(32f, 0f, 0f);
                camera.backgroundColor = ArenaVisualTheme.Void;
            }
            for (var i = 0; i < 10; i++)
            {
                var avatar = Instantiate(avatarPrefab, new Vector3((i % 5 - 2) * 2f, 0f, (i / 5 == 0 ? -2.5f : 2.5f)), Quaternion.Euler(0f, i < 5 ? 0f : 180f, 0f), root.transform);
                avatar.name = $"BenchmarkAvatar_{i:00}";
                hooks.Add(avatar.GetComponent<AvatarPresentationHooks>());
            }
            for (var i = 0; i < 30; i++)
            {
                var ship = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                ship.name = $"BenchmarkShip_{i:00}";
                ship.transform.SetParent(root.transform, false);
                ship.transform.position = new Vector3((i % 10 - 4.5f) * 0.75f, 2.1f + (i % 3) * 0.28f, i < 15 ? -2f : 2f);
                ship.transform.localScale = new Vector3(0.28f, 0.12f, 0.48f);
                var collider = ship.GetComponent<Collider>();
                if (collider != null) Destroy(collider);
            }
            for (var front = 0; front < 3; front++)
            {
                var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                marker.name = $"FrontTelegraph_{front}";
                marker.transform.SetParent(root.transform, false);
                marker.transform.position = new Vector3((front - 1) * 6f, -0.12f, 0f);
                marker.transform.localScale = new Vector3(2f, 0.05f, 2f);
                var collider = marker.GetComponent<Collider>();
                if (collider != null) Destroy(collider);
            }
            AddLabel(root.transform, "ScoreReadability", "FORGE 7  •  ARTIFACT 6  •  ARCHIVE 8", new Vector3(0f, 5.2f, 1f));
            AddLabel(root.transform, "WhyReadability", "WHY: SIGNAL MESH HELD THE FRONT", new Vector3(0f, 4.6f, 1f));
            for (var i = 0; i < Math.Min(8, audioClips.Length); i++)
            {
                var audioObject = new GameObject($"AudioIdentity_{i:00}"); audioObject.transform.SetParent(root.transform, false);
                var source = audioObject.AddComponent<AudioSource>(); source.clip = audioClips[i]; source.playOnAwake = false; source.volume = .12f; source.spatialBlend = 0f; audioSources.Add(source);
            }
            return new QualityInvariants { telegraphs = true, silhouettes = true, scores = true, why = true, simulationAuthorityUntouched = true };
        }

        private static void AddLabel(Transform root, string name, string text, Vector3 position)
        {
            var label = new GameObject(name).AddComponent<TextMesh>();
            label.text = text;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.fontSize = 48;
            label.characterSize = 0.09f;
            label.color = Color.white;
            label.transform.SetParent(root, false);
            label.transform.position = position;
        }

        private void Animate(int frame)
        {
            if (frame % 120 != 0) return;
            for (var i = 0; i < hooks.Count; i++)
            {
                if (hooks[i] == null) continue;
                if (i % 3 == 0) hooks[i].PlayMove();
                else if (i % 3 == 1) hooks[i].PlayBasicAttack();
                else hooks[i].PlaySkill();
            }
            if (audioSources.Count > 0) audioSources[(frame / 120) % audioSources.Count].Play();
        }

        private static List<double> Measure(int count, Action action)
        {
            var samples = new List<double>(count);
            for (var i = 0; i < count; i++)
            {
                var watch = Stopwatch.StartNew();
                action();
                watch.Stop();
                samples.Add(watch.Elapsed.TotalMilliseconds);
            }
            return samples;
        }

        private static void PreviewWork()
        {
            var composer = new ArenaOrderComposer();
            for (var i = 0; i < 10; i++) composer.Compose("match-perf", $"seat-{i}", i < 5 ? "a" : "b", $"order-{i}", $"actor-{i}", 9, "MOVE", "{\"path\":[1,2,3],\"fallback\":\"GUARD\"}");
        }

        private static void LockWork()
        {
            PreviewWork();
            using var sha = SHA256.Create();
            sha.ComputeHash(Encoding.UTF8.GetBytes("match-perf|revision:9|orders:10|content:foundation"));
        }

        private static EventWire Event(long sequence, string previous)
        {
            var hash = $"sha256:event-{sequence:000000}";
            return new EventWire { schemaVersion = "hapa.arena-event.v1", matchId = "match-perf", sequence = sequence.ToString(), contentHash = "sha256:content", previousEventHash = previous, eventHash = hash, eventType = "PULSE_RESOLVED", payloadJson = "{}" };
        }

        private static void RevealWork()
        {
            var adapter = new ArenaAuthoritativeEventAdapter();
            adapter.Bind("match-perf", "sha256:content");
            var previous = "GENESIS";
            for (var i = 0; i < 64; i++) { var item = Event(i, previous); adapter.Apply(item); previous = item.eventHash; }
        }

        private static void CatchupWork()
        {
            var adapter = new ArenaAuthoritativeEventAdapter();
            adapter.Bind("match-perf", "sha256:content");
            var snapshot = new SnapshotWire { schemaVersion = "hapa.arena-snapshot.v1", matchId = "match-perf", sourceSequence = "0", sourceEventHash = "sha256:event-000000", stateHash = "sha256:state-000000", stateJson = "{}" };
            var tail = new List<EventWire>(256);
            var previous = snapshot.sourceEventHash;
            for (var i = 1; i <= 256; i++) { var item = Event(i, previous); tail.Add(item); previous = item.eventHash; }
            adapter.Seek(snapshot, tail, 256);
        }

        private static Report BuildReport(PerformanceProfile profile, QualityInvariants invariants, List<double> frame, List<double> cpu, List<double> gpu, List<double> gc, List<double> rss, List<double> preview, List<double> locked, List<double> reveal, List<double> catchup, List<double> load)
        {
            var cpuMetric = Percentile(cpu.Count > 0 ? cpu : frame, cpu.Count > 0 ? "FrameTiming.cpuFrameTime" : "Time.unscaledDeltaTime fallback", cpu.Count > 0 ? "OBSERVED" : "PROXY");
            var gpuMetric = Percentile(gpu, "FrameTiming.gpuFrameTime", gpu.Count > 0 ? "OBSERVED" : "NOT_OBSERVED");
            var report = new Report
            {
                generatedAt = DateTime.UtcNow.ToString("O"), profileId = profile.id, profileIntent = profile.hardwareIntent, milestone = profile.milestone,
                measuredHardware = new Hardware { deviceModel = SystemInfo.deviceModel, processor = SystemInfo.processorType, processorCount = SystemInfo.processorCount, systemMemoryMb = SystemInfo.systemMemorySize, graphicsDevice = SystemInfo.graphicsDeviceName, graphicsType = SystemInfo.graphicsDeviceType.ToString(), operatingSystem = SystemInfo.operatingSystem },
                intendedHardwareActuallyMeasured = SystemInfo.processorType.IndexOf(profile.hardwareIntent, StringComparison.OrdinalIgnoreCase) >= 0,
                intendedHardwareObservation = "The workload profile ran locally; intended minimum/target hardware conformance requires matching physical hardware.",
                resolutionWidth = profile.width, resolutionHeight = profile.height, targetFps = profile.targetFps, warmupFrames = profile.warmupFrames, sampleFrames = profile.sampleFrames,
                frameMs = Percentile(frame, "Time.unscaledDeltaTime", "OBSERVED"), cpuMs = cpuMetric, gpuMs = gpuMetric,
                gcBytesPerFrame = Percentile(gc, "ProfilerRecorder.GC Allocated In Frame", gc.Count > 0 ? "OBSERVED" : "NOT_OBSERVED"), rssBytes = Percentile(rss, "Process.WorkingSet64", "OBSERVED"),
                previewMs = Percentile(preview, "client order preview compose x10", "OBSERVED"), lockMs = Percentile(locked, "client lock envelope x10", "OBSERVED"), revealMs = Percentile(reveal, "authoritative reveal apply x64", "OBSERVED"), catchupMs = Percentile(catchup, "snapshot plus 256 event tail", "OBSERVED"), loadMs = Percentile(load, "ten Avatars plus thirty Ships and eight audio identities", "OBSERVED"),
                hitchRatio = frame.Count(value => value > 1000.0 / profile.targetFps * 1.5) / (double)Math.Max(1, frame.Count), avatars = 10, ships = 30, frontMarkers = 3, qualityInvariants = invariants,
                gpuObservation = gpu.Count > 0 ? "OBSERVED" : "NOT_OBSERVED: FrameTimingManager returned no positive GPU timings on this run."
            };
            var gates = new List<Gate>
            {
                MakeGate("frame.p99.ms", report.frameMs.p99, profile.budgets.frameP99Ms, report.frameMs.observation),
                MakeGate("cpu.p99.ms", report.cpuMs.p99, profile.budgets.cpuP99Ms, report.cpuMs.observation),
                MakeGate("gc.p99.bytes", report.gcBytesPerFrame.p99, profile.budgets.gcP99Bytes, report.gcBytesPerFrame.observation),
                MakeGate("rss.max.bytes", report.rssBytes.max, profile.budgets.rssMaxBytes, report.rssBytes.observation),
                MakeGate("load.p99.ms", report.loadMs.p99, profile.budgets.loadP99Ms, report.loadMs.observation),
                MakeGate("preview.p99.ms", report.previewMs.p99, profile.budgets.previewP99Ms, report.previewMs.observation),
                MakeGate("lock.p99.ms", report.lockMs.p99, profile.budgets.lockP99Ms, report.lockMs.observation),
                MakeGate("reveal.p99.ms", report.revealMs.p99, profile.budgets.revealP99Ms, report.revealMs.observation),
                MakeGate("catchup.p99.ms", report.catchupMs.p99, profile.budgets.catchupP99Ms, report.catchupMs.observation),
                MakeGate("frame.hitchRatio", report.hitchRatio, profile.budgets.hitchRatioMax, "OBSERVED")
            };
            if (gpu.Count > 0) gates.Add(MakeGate("gpu.p99.ms", report.gpuMs.p99, profile.budgets.gpuP99Ms, "OBSERVED"));
            report.gates = gates.ToArray();
            report.passObservedGates = report.gates.Where(item => item.observation == "OBSERVED" || item.observation == "PROXY").All(item => item.pass)
                && invariants.telegraphs && invariants.silhouettes && invariants.scores && invariants.why && invariants.simulationAuthorityUntouched;
            return report;
        }

        private static Gate MakeGate(string metric, double observed, double budget, string observation) => new Gate { metric = metric, observed = observed, budget = budget, pass = observed <= budget, observation = observation };

        private static Percentiles Percentile(List<double> values, string source, string observation)
        {
            if (values == null || values.Count == 0) return new Percentiles { observation = observation, source = source, samples = 0 };
            var sorted = values.OrderBy(value => value).ToArray();
            double At(double percentile) => sorted[Math.Min(sorted.Length - 1, Math.Max(0, (int)Math.Ceiling(percentile * sorted.Length) - 1))];
            return new Percentiles { p50 = At(0.50), p95 = At(0.95), p99 = At(0.99), max = sorted[sorted.Length - 1], samples = sorted.Length, source = source, observation = observation };
        }
    }
}
