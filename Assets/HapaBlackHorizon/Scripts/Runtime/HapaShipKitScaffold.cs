using System;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace HapaBlackHorizon.Runtime
{
    internal static class HapaShipKitScaffold
    {
        private const string KitExteriorRootName = "_KitShipExterior";
        private const string InteriorRootName = "_WalkableInterior";
        private const string InteriorEntryAnchorName = "BH_InteriorEntryAnchor";

        private const string Akorn = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.05-Spaceship Akorn/Spaceship/P_Spaceship_Akorn_Mark_2.prefab";
        private const string Ptolemy = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Spaceship/P_Station UNC Ptolemy.prefab";
        private const string Walkyrie = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.07-Spaceship Walkyrie/Spaceship/P_Spaceship_Walkyrie_Mark_1.prefab";
        private const string InfinityOrbit = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Spaceship/P_Spaceship_Infinity_Mark_1_OrbitMode.prefab";
        private const string Constellation = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.11-Spaceship Constellation_R1/P_Spaceship_Constellation_Mark_1_FlyMode.prefab";
        private const string Falabella = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.12-Spaceship Falabella & Magellan R1/Spaceship/P_Spaceship_Falabella_FlyMode.prefab";
        private const string Isabella = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.13-Spaceships Kit 1.0/Spaceship/P_Spaceship_Isabella_Mark_1.prefab";
        private const string Lullaby = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.13-Spaceships Kit 1.0/Spaceship/P_Spaceship_Lullaby_Mark_1.prefab";
        private const string Aquila = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.16-Spaceship Aquila/Spaceship/P_Spaceship_Aquila_Mark_1.prefab";

        private const string CommandCenter = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.13-Spaceships Kit 1.0/Interiors/P_Command_Center_01.prefab";
        private const string InfinityInterior = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Infinity_interior_01.prefab";
        private const string InteriorRoom = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Room_01.prefab";
        private const string InteriorModule01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_01.prefab";
        private const string InteriorModule02 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_02.prefab";
        private const string InteriorModule03 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_03.prefab";
        private const string InteriorModule04 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_04.prefab";
        private const string StationRoom = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Props/P_Room_Space_Station_01.prefab";
        private const string Corridor = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Legos examples/For Noobs/P_Corridor_Large_01.prefab";
        private const string ConsoleGroup = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Console_Group_01.prefab";
        private const string Radar = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Big_Radar_01.prefab";
        private const string HoloTable = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Props/P_Holo_Table_01.prefab";
        private const string Reactor = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Reactor_ColdFusion_01.prefab";
        private const string CryoPod = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Cryo_Pod_01.prefab";
        private const string Screen = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Screen_01.prefab";

        public static bool TryBuildExterior(Transform visualRoot, FleetNode node, string shipClass)
        {
            var prefab = LoadPrefab(ResolveExteriorPath(node, shipClass));
            if (prefab == null)
            {
                return false;
            }

            var instance = InstantiatePrefab(prefab, visualRoot, KitExteriorRootName);
            if (instance == null)
            {
                return false;
            }

            RemoveRuntimeConflicts(instance);
            FitToBounds(instance.transform, ResolveExteriorTargetSize(node), new Vector3(0f, 0f, 0f));
            return true;
        }

        public static bool TryBuildInterior(
            Transform shipRoot,
            FleetNode node,
            Color accentColor,
            out Transform interiorRoot,
            out Transform entryAnchor)
        {
            interiorRoot = new GameObject(InteriorRootName).transform;
            interiorRoot.SetParent(shipRoot, false);
            interiorRoot.localPosition = new Vector3(0f, -0.2f, 0f);
            interiorRoot.localRotation = Quaternion.identity;
            interiorRoot.localScale = Vector3.one;

            entryAnchor = new GameObject(InteriorEntryAnchorName).transform;
            entryAnchor.SetParent(interiorRoot, false);
            entryAnchor.localPosition = new Vector3(0f, 1.7f, -5.2f);
            entryAnchor.localRotation = Quaternion.Euler(0f, 0f, 0f);

            var rooms = node?.rooms;
            if (rooms == null || rooms.Length == 0)
            {
                rooms = new[] { "Bridge", "Operations", "Cargo Bay" };
            }

            var roomCount = Mathf.Clamp(rooms.Length, 3, 6);
            for (var i = 0; i < roomCount; i++)
            {
                var roomName = rooms[Mathf.Min(i, rooms.Length - 1)];
                var z = i * 8.5f;
                CreateRoom(interiorRoot, node, roomName, i, new Vector3(0f, 0f, z), accentColor);

                if (i < roomCount - 1)
                {
                    CreateCorridor(interiorRoot, i, new Vector3(0f, 0f, z + 4.25f), accentColor);
                }
            }

            CreateInteriorOverviewLabel(interiorRoot, node, accentColor);
            interiorRoot.gameObject.SetActive(false);
            return true;
        }

        private static void CreateRoom(Transform root, FleetNode node, string roomName, int index, Vector3 localPosition, Color accentColor)
        {
            var room = new GameObject($"BH_Room_{index:00}_{SanitizeName(roomName)}");
            room.transform.SetParent(root, false);
            room.transform.localPosition = localPosition;

            var prefab = LoadPrefab(ResolveRoomPrefab(roomName, index));
            var module = InstantiatePrefab(prefab, room.transform, "_KitRoomModule");
            if (module != null)
            {
                RemoveRuntimeConflicts(module);
                FitToBounds(module.transform, 6.8f, Vector3.zero);
            }

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "BH_WalkableFloorCollider";
            floor.transform.SetParent(room.transform, false);
            floor.transform.localPosition = new Vector3(0f, -0.12f, 0f);
            floor.transform.localScale = new Vector3(7.2f, 0.18f, 6.4f);
            AssignMaterial(floor, CreateMaterial("Walkable Deck", new Color(0.025f, 0.04f, 0.06f), accentColor * 0.35f));

            var marker = room.AddComponent<HapaShipInteriorRoom>();
            marker.Configure(node?.id, roomName, ResolveDutyHint(node, index));

            var prop = LoadPrefab(ResolveRoomProp(roomName));
            var propInstance = InstantiatePrefab(prop, room.transform, "_RoomControlProp");
            if (propInstance != null)
            {
                RemoveRuntimeConflicts(propInstance);
                FitToBounds(propInstance.transform, 1.6f, new Vector3(0f, 0.9f, 1.8f));
            }

            CreateRoomReadabilityLights(room.transform, index, accentColor);
            CreateRoomLabel(room.transform, roomName, ResolveDutyHint(node, index), accentColor);
        }

        private static void CreateCorridor(Transform root, int index, Vector3 localPosition, Color accentColor)
        {
            var corridorObject = new GameObject($"BH_Corridor_{index:00}_{index + 1:00}");
            corridorObject.transform.SetParent(root, false);
            corridorObject.transform.localPosition = localPosition;

            var corridor = InstantiatePrefab(LoadPrefab(Corridor), corridorObject.transform, "_KitCorridor");
            if (corridor != null)
            {
                RemoveRuntimeConflicts(corridor);
                FitToBounds(corridor.transform, 4.2f, Vector3.zero);
            }

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "BH_WalkableCorridorCollider";
            floor.transform.SetParent(corridorObject.transform, false);
            floor.transform.localPosition = Vector3.zero;
            floor.transform.localScale = new Vector3(3.3f, 0.14f, 4.1f);
            AssignMaterial(floor, CreateMaterial("Walkable Corridor", new Color(0.02f, 0.03f, 0.045f), accentColor * 0.25f));
        }

        private static void CreateRoomLabel(Transform parent, string roomName, string dutyHint, Color color)
        {
            var label = new GameObject("BH_RoomLabel");
            label.transform.SetParent(parent, false);
            label.transform.localPosition = new Vector3(0f, 2.4f, -2.4f);
            label.transform.localRotation = Quaternion.Euler(20f, 0f, 0f);

            var text = label.AddComponent<TextMesh>();
            text.text = roomName + "\n" + dutyHint;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 30;
            text.characterSize = 0.018f;
            text.color = color;
        }

        private static void CreateRoomReadabilityLights(Transform parent, int index, Color accentColor)
        {
            var root = parent.Find("BH_InteriorReadabilityLights");
            if (root == null)
            {
                root = new GameObject("BH_InteriorReadabilityLights").transform;
                root.SetParent(parent, false);
            }

            var key = new GameObject("BH_InteriorKeyLight_" + index.ToString("00"));
            key.transform.SetParent(root, false);
            key.transform.localPosition = new Vector3(-2.4f, 2.35f, -1.9f);
            var keyLight = key.AddComponent<Light>();
            keyLight.type = LightType.Point;
            keyLight.color = Color.Lerp(Color.white, accentColor, 0.35f);
            keyLight.intensity = 1.45f;
            keyLight.range = 7.2f;
            keyLight.shadows = LightShadows.None;

            var panel = new GameObject("BH_InteriorPanelWash_" + index.ToString("00"));
            panel.transform.SetParent(root, false);
            panel.transform.localPosition = new Vector3(1.9f, 1.55f, -2.7f);
            var panelLight = panel.AddComponent<Light>();
            panelLight.type = LightType.Point;
            panelLight.color = accentColor;
            panelLight.intensity = 1.15f;
            panelLight.range = 5.8f;
            panelLight.shadows = LightShadows.None;
        }

        private static void CreateInteriorOverviewLabel(Transform root, FleetNode node, Color color)
        {
            var label = new GameObject("BH_InteriorNodeLabel");
            label.transform.SetParent(root, false);
            label.transform.localPosition = new Vector3(0f, 3.2f, -6.2f);

            var text = label.AddComponent<TextMesh>();
            text.text = (node?.displayName ?? node?.id ?? "Hapa Node") + "\n" + (node?.shipClass ?? "Walkable Ship");
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 32;
            text.characterSize = 0.018f;
            text.color = color;
        }

        private static string ResolveExteriorPath(FleetNode node, string shipClass)
        {
            var normalized = ((node?.nodeType ?? string.Empty) + " " + (shipClass ?? string.Empty) + " " + (node?.visual?.prefabHint ?? string.Empty)).ToLowerInvariant();

            if (normalized.Contains("command") || normalized.Contains("carrier") || normalized.Contains("dev-proto"))
            {
                return InfinityOrbit;
            }

            if (normalized.Contains("telemetry") || normalized.Contains("sensor") || normalized.Contains("lance"))
            {
                return Akorn;
            }

            if (normalized.Contains("forge") || normalized.Contains("shipyard"))
            {
                return Isabella;
            }

            if (normalized.Contains("media") || normalized.Contains("foundry"))
            {
                return Lullaby;
            }

            if (normalized.Contains("key") || normalized.Contains("vault") || normalized.Contains("shield"))
            {
                return Falabella;
            }

            if (normalized.Contains("archive") || normalized.Contains("wiki") || normalized.Contains("kernel") || normalized.Contains("truth"))
            {
                return Ptolemy;
            }

            if (normalized.Contains("logistics") || normalized.Contains("task"))
            {
                return Constellation;
            }

            if (normalized.Contains("comms") || normalized.Contains("chat"))
            {
                return Aquila;
            }

            return Walkyrie;
        }

        private static string ResolveRoomPrefab(string roomName, int index)
        {
            var normalized = (roomName ?? string.Empty).ToLowerInvariant();
            if (normalized.Contains("bridge") || normalized.Contains("comms") || normalized.Contains("holo") || normalized.Contains("command"))
            {
                return CommandCenter;
            }

            if (normalized.Contains("archive") || normalized.Contains("sensor") || normalized.Contains("projection") || normalized.Contains("index"))
            {
                return StationRoom;
            }

            if (normalized.Contains("reactor") || normalized.Contains("forge") || normalized.Contains("armory") || normalized.Contains("core"))
            {
                return InteriorModule04;
            }

            if (normalized.Contains("med") || normalized.Contains("crew") || normalized.Contains("replay"))
            {
                return InteriorRoom;
            }

            return (index % 4) switch
            {
                0 => InfinityInterior,
                1 => InteriorModule01,
                2 => InteriorModule02,
                _ => InteriorModule03
            };
        }

        private static string ResolveRoomProp(string roomName)
        {
            var normalized = (roomName ?? string.Empty).ToLowerInvariant();
            if (normalized.Contains("sensor") || normalized.Contains("telemetry") || normalized.Contains("navigation"))
            {
                return Radar;
            }

            if (normalized.Contains("holo") || normalized.Contains("bridge") || normalized.Contains("projection") || normalized.Contains("comms"))
            {
                return HoloTable;
            }

            if (normalized.Contains("reactor") || normalized.Contains("forge") || normalized.Contains("core"))
            {
                return Reactor;
            }

            if (normalized.Contains("med") || normalized.Contains("crew"))
            {
                return CryoPod;
            }

            if (normalized.Contains("archive") || normalized.Contains("proof") || normalized.Contains("index"))
            {
                return Screen;
            }

            return ConsoleGroup;
        }

        private static string ResolveDutyHint(FleetNode node, int index)
        {
            var duties = node?.duties;
            if (duties == null || duties.Length == 0)
            {
                return "Crew duty socket";
            }

            return duties[Mathf.Abs(index) % duties.Length];
        }

        private static float ResolveExteriorTargetSize(FleetNode node)
        {
            var size = node?.stats?.size ?? 5;
            return Mathf.Lerp(3.2f, 6.8f, Mathf.InverseLerp(2f, 10f, size));
        }

        private static void FitToBounds(Transform root, float targetLargestAxis, Vector3 localCenter)
        {
            var bounds = BuildBounds(root);
            var largest = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            if (largest > 0.001f)
            {
                root.localScale *= targetLargestAxis / largest;
            }

            bounds = BuildBounds(root);
            root.localPosition += localCenter - root.InverseTransformPoint(bounds.center);
        }

        private static Bounds BuildBounds(Transform root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
            {
                return new Bounds(root.position, Vector3.one);
            }

            var bounds = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            return bounds;
        }

        private static GameObject LoadPrefab(string path)
        {
#if UNITY_EDITOR
            if (string.IsNullOrWhiteSpace(path))
            {
                return null;
            }

            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
#else
            return null;
#endif
        }

        private static GameObject InstantiatePrefab(GameObject prefab, Transform parent, string instanceName)
        {
            if (prefab == null)
            {
                return null;
            }

            var instance = UnityEngine.Object.Instantiate(prefab, parent, false);
            instance.name = instanceName;
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            return instance;
        }

        private static void RemoveRuntimeConflicts(GameObject instance)
        {
            foreach (var behaviour in instance.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (behaviour == null)
                {
                    continue;
                }

                var componentNamespace = behaviour.GetType().Namespace ?? string.Empty;
                if (!componentNamespace.StartsWith("HapaBlackHorizon", StringComparison.Ordinal))
                {
                    behaviour.enabled = false;
                }
            }

            foreach (var camera in instance.GetComponentsInChildren<Camera>(true))
            {
                camera.enabled = false;
            }

            foreach (var listener in instance.GetComponentsInChildren<AudioListener>(true))
            {
                listener.enabled = false;
            }
        }

        private static void AssignMaterial(GameObject target, Material material)
        {
            var renderer = target.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }

        private static Material CreateMaterial(string materialName, Color baseColor, Color emission)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader)
            {
                name = "BH Runtime " + materialName
            };

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", baseColor);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", baseColor);
            }

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission);
            }

            return material;
        }

        private static string SanitizeName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "Room";
            }

            foreach (var invalid in System.IO.Path.GetInvalidFileNameChars())
            {
                value = value.Replace(invalid, '_');
            }

            return value.Replace(' ', '_');
        }
    }

    [DisallowMultipleComponent]
    public sealed class HapaShipInteriorRoom : MonoBehaviour
    {
        [SerializeField] private string nodeId;
        [SerializeField] private string roomName;
        [SerializeField] private string dutyHint;

        public string NodeId => nodeId;
        public string RoomName => roomName;
        public string DutyHint => dutyHint;

        public void Configure(string node, string room, string duty)
        {
            nodeId = node ?? string.Empty;
            roomName = room ?? string.Empty;
            dutyHint = duty ?? string.Empty;
        }
    }
}
