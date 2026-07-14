using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace HapaBlackHorizon.EditorVerification
{
    public static class HapaBlackHorizonStandaloneBuilder
    {
        private static readonly string DefaultBuildPath = Path.GetFullPath(
            Path.Combine(Application.dataPath, "..", "Builds", "HapaBlackHorizon.app"));
        private const string ReportPath = "/tmp/hapa_black_horizon_standalone_build_report.json";

        [MenuItem("Hapa/Black Horizon/Build Standalone Player")]
        public static void BuildStandalonePlayer()
        {
            if (!HapaBlackHorizonDemoLauncher.EnsureSceneInBuildSettings())
            {
                WriteReport("Failed", "MVP scene missing from build settings.", "", 0, 0);
                throw new InvalidOperationException("Hapa Black Horizon MVP scene is missing.");
            }

            if (!HapaShipKitRuntimeBinder.BindScene(HapaBlackHorizonDemoLauncher.ScenePath, saveScene: true, out var bindMessage))
            {
                WriteReport("Failed", bindMessage, "", 0, 0);
                throw new InvalidOperationException(bindMessage);
            }

            Debug.Log(bindMessage);

            var buildPath = Environment.GetEnvironmentVariable("HAPA_BLACK_HORIZON_BUILD_PATH");
            if (string.IsNullOrWhiteSpace(buildPath))
            {
                buildPath = DefaultBuildPath;
            }

            var outputDirectory = Path.GetDirectoryName(buildPath);
            if (!string.IsNullOrWhiteSpace(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            if (Directory.Exists(buildPath) || File.Exists(buildPath))
            {
                FileUtil.DeleteFileOrDirectory(buildPath);
                FileUtil.DeleteFileOrDirectory(buildPath + ".meta");
            }

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneOSX);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { HapaBlackHorizonDemoLauncher.ScenePath },
                locationPathName = buildPath,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            WriteReport(
                summary.result.ToString(),
                summary.result == BuildResult.Succeeded ? "Build succeeded." : "Build failed.",
                buildPath,
                summary.totalErrors,
                summary.totalWarnings);

            if (summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException($"Hapa Black Horizon standalone build failed: {summary.result}");
            }

            StageGeneratedData(buildPath);
            Debug.Log($"[Hapa Black Horizon] Standalone build ready: {buildPath}");
        }

        private static void StageGeneratedData(string buildPath)
        {
            var generatedSource = Path.Combine(Application.dataPath, "HapaBlackHorizon/Data/Generated");
            if (!Directory.Exists(generatedSource))
            {
                Debug.LogWarning($"[Hapa Black Horizon] Generated data source is missing: {generatedSource}");
                return;
            }

            var roots = new[]
            {
                Path.GetDirectoryName(buildPath) ?? string.Empty,
                buildPath,
                Path.Combine(buildPath, "Contents"),
                Path.Combine(buildPath, "Contents/Resources")
            };

            for (var i = 0; i < roots.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(roots[i]))
                {
                    continue;
                }

                StageDataFolder(
                    generatedSource,
                    Path.Combine(roots[i], "Assets/HapaBlackHorizon/Data/Generated"));

                var redTemporarySource = Path.Combine(Application.dataPath, "HapaBlackHorizon/Data/RedTemporary");
                if (Directory.Exists(redTemporarySource))
                {
                    StageDataFolder(
                        redTemporarySource,
                        Path.Combine(roots[i], "Assets/HapaBlackHorizon/Data/RedTemporary"));
                }
            }
        }

        private static void StageDataFolder(string source, string destination)
        {
            if (Directory.Exists(destination))
            {
                FileUtil.DeleteFileOrDirectory(destination);
            }

            Directory.CreateDirectory(Path.GetDirectoryName(destination) ?? destination);
            FileUtil.CopyFileOrDirectory(source, destination);
        }

        private static void WriteReport(string result, string message, string buildPath, int errors, int warnings)
        {
            var json =
                "{\n" +
                $"  \"generatedAtUtc\": \"{DateTime.UtcNow:O}\",\n" +
                $"  \"result\": \"{Escape(result)}\",\n" +
                $"  \"message\": \"{Escape(message)}\",\n" +
                $"  \"scene\": \"{Escape(HapaBlackHorizonDemoLauncher.ScenePath)}\",\n" +
                $"  \"buildPath\": \"{Escape(buildPath)}\",\n" +
                $"  \"errors\": {errors},\n" +
                $"  \"warnings\": {warnings}\n" +
                "}\n";
            File.WriteAllText(ReportPath, json);
        }

        private static string Escape(string value)
        {
            return (value ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}
