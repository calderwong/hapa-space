using System;
using System.IO;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [Serializable]
    public sealed class RoomPanelManifest
    {
        public string schemaVersion;
        public string generatedAt;
        public RoomPanelManifestRef manifestRef = new RoomPanelManifestRef();
        public RoomPanelPreset[] nodeTypePresets = Array.Empty<RoomPanelPreset>();

        public RoomPanelPreset FindPreset(string nodeType)
        {
            if (string.IsNullOrWhiteSpace(nodeType) || nodeTypePresets == null)
            {
                return null;
            }

            for (var i = 0; i < nodeTypePresets.Length; i++)
            {
                var preset = nodeTypePresets[i];
                if (preset != null && string.Equals(preset.nodeType, nodeType, StringComparison.OrdinalIgnoreCase))
                {
                    return preset;
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class RoomPanelManifestRef
    {
        public string manifestId;
        public string manifestHash;
        public string manifestPath;
    }

    [Serializable]
    public sealed class RoomPanelPreset
    {
        public string presetId;
        public string nodeType;
        public RoomPanelRoom[] rooms = Array.Empty<RoomPanelRoom>();

        public int PanelCount()
        {
            var count = 0;
            if (rooms == null)
            {
                return count;
            }

            for (var i = 0; i < rooms.Length; i++)
            {
                count += rooms[i]?.panels?.Length ?? 0;
            }

            return count;
        }

        public int BackedPanelCount()
        {
            var count = 0;
            if (rooms == null)
            {
                return count;
            }

            for (var i = 0; i < rooms.Length; i++)
            {
                var panels = rooms[i]?.panels;
                if (panels == null)
                {
                    continue;
                }

                for (var j = 0; j < panels.Length; j++)
                {
                    var backingType = panels[j]?.backing?.type;
                    if (!string.IsNullOrWhiteSpace(backingType) &&
                        !string.Equals(backingType, "placeholder", StringComparison.OrdinalIgnoreCase))
                    {
                        count++;
                    }
                }
            }

            return count;
        }
    }

    [Serializable]
    public sealed class RoomPanelRoom
    {
        public string roomName;
        public string dutyHint;
        public RoomPanelDefinition[] panels = Array.Empty<RoomPanelDefinition>();
    }

    [Serializable]
    public sealed class RoomPanelDefinition
    {
        public string id;
        public string label;
        public string group;
        public string kind;
        public string truthStatus;
        public string commandSafety;
        public string summary;
        public string provenance;
        public RoomPanelBacking backing = new RoomPanelBacking();
    }

    [Serializable]
    public sealed class RoomPanelBacking
    {
        public string type;
        public string source;
        public string href;
        public string command;
        public string query;
    }

    [DisallowMultipleComponent]
    public sealed class RoomPanelManifestLoader : MonoBehaviour
    {
        private const string GeneratedRoomPanelManifestPath = "Assets/HapaBlackHorizon/Data/Generated/room_panel_presets.json";

        [SerializeField] private TextAsset roomPanelAsset;
        [SerializeField] private string[] roomPanelSearchPaths =
        {
            GeneratedRoomPanelManifestPath
        };

        public RoomPanelManifest CurrentManifest { get; private set; }
        public string LoadedRoomPanelPath { get; private set; }

        public RoomPanelManifest LoadRoomPanelManifest(bool required = false)
        {
            string json = null;
            LoadedRoomPanelPath = null;

            if (roomPanelAsset != null)
            {
                json = roomPanelAsset.text;
                LoadedRoomPanelPath = roomPanelAsset.name;
            }
            else
            {
                json = ReadFirstAvailable(out var sourcePath);
                LoadedRoomPanelPath = sourcePath;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                CurrentManifest = null;
                if (required)
                {
                    throw new FileNotFoundException("No room panel preset manifest found at " + GeneratedRoomPanelManifestPath + ".");
                }

                return null;
            }

            CurrentManifest = JsonUtility.FromJson<RoomPanelManifest>(json);
            Normalize(CurrentManifest);
            return CurrentManifest;
        }

        public RoomPanelPreset FindPreset(FleetNode node)
        {
            return CurrentManifest?.FindPreset(node?.nodeType);
        }

        private string ReadFirstAvailable(out string sourcePath)
        {
            EnsureSearchPaths();
            foreach (var candidate in roomPanelSearchPaths)
            {
                if (string.IsNullOrWhiteSpace(candidate))
                {
                    continue;
                }

                var absolutePath = ToAbsoluteProjectPath(candidate);
                if (!File.Exists(absolutePath))
                {
                    continue;
                }

                sourcePath = candidate;
                return File.ReadAllText(absolutePath);
            }

            sourcePath = null;
            return null;
        }

        private void EnsureSearchPaths()
        {
            if (roomPanelSearchPaths != null && roomPanelSearchPaths.Length > 0)
            {
                return;
            }

            roomPanelSearchPaths = new[] { GeneratedRoomPanelManifestPath };
        }

        private static string ToAbsoluteProjectPath(string assetOrAbsolutePath)
        {
            if (Path.IsPathRooted(assetOrAbsolutePath))
            {
                return assetOrAbsolutePath;
            }

            var projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            return string.IsNullOrEmpty(projectRoot)
                ? assetOrAbsolutePath
                : Path.Combine(projectRoot, assetOrAbsolutePath);
        }

        private static void Normalize(RoomPanelManifest manifest)
        {
            if (manifest == null)
            {
                throw new InvalidDataException("Room panel manifest JSON could not be parsed.");
            }

            manifest.manifestRef ??= new RoomPanelManifestRef();
            manifest.nodeTypePresets ??= Array.Empty<RoomPanelPreset>();
            for (var i = 0; i < manifest.nodeTypePresets.Length; i++)
            {
                var preset = manifest.nodeTypePresets[i] ?? new RoomPanelPreset();
                manifest.nodeTypePresets[i] = preset;
                preset.rooms ??= Array.Empty<RoomPanelRoom>();
            }
        }
    }
}
