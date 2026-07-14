using System;
using System.Collections.Generic;
using UnityEngine;

namespace HapaBlackHorizon.Runtime
{
    [DisallowMultipleComponent]
    public sealed class HapaShipKitRuntimeLibrary : MonoBehaviour
    {
        [Serializable]
        public sealed class PrefabEntry
        {
            public string assetPath;
            public GameObject prefab;
        }

        [Serializable]
        public sealed class MaterialEntry
        {
            public string assetPath;
            public Material material;
        }

        public static readonly string[] RequiredPrefabPaths =
        {
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.05-Spaceship Akorn/Spaceship/P_Spaceship_Akorn_Mark_2.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Spaceship/P_Station UNC Ptolemy.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.07-Spaceship Walkyrie/Spaceship/P_Spaceship_Walkyrie_Mark_1.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.11-Spaceship Constellation_R1/P_Spaceship_Constellation_Mark_1_FlyMode.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.12-Spaceship Falabella & Magellan R1/Spaceship/P_Spaceship_Falabella_FlyMode.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.13-Spaceships Kit 1.0/Spaceship/P_Spaceship_Isabella_Mark_1.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.13-Spaceships Kit 1.0/Spaceship/P_Spaceship_Lullaby_Mark_1.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.16-Spaceship Aquila/Spaceship/P_Spaceship_Aquila_Mark_1.prefab",
            "Assets/HapaBlackHorizon/Prefabs/Generated/BH_GeneratedShip_hapa_telemetry_node_AWACS.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Props/P_Space_Base_Module_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Props/P_Space_Base_Module_01_B.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Props/P_Space_Base_Module_01_C.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Legos examples/For Pros/P_Base_ComStation_A.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Legos examples/For Pros/P_Base_RadarStation_A.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.16-Spaceship Aquila/Props/P_Big_Base_Military_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.12-Spaceship Falabella & Magellan R1/Spaceship/P_Stargate_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Stargate_04.prefab",
            "Assets/HapaBlackHorizon/Prefabs/KitLibrary/hull/BH_KitModule_ship_frigate_walkyrie.prefab",
            "Assets/HapaBlackHorizon/Prefabs/KitLibrary/hull/BH_KitModule_ship_runner_akorn.prefab",
            "Assets/HapaBlackHorizon/Prefabs/KitLibrary/hull/BH_KitModule_ship_scout_oblivion_drone.prefab",
            "Assets/HapaBlackHorizon/Prefabs/KitLibrary/hull/BH_KitModule_station_core_ptolemy.prefab",
            "Assets/HapaBlackHorizon/Prefabs/KitLibrary/district/BH_KitModule_station_module_space_base.prefab",
            "Assets/HapaBlackHorizon/Prefabs/KitLibrary/artifact/BH_KitModule_artifact_crystal_keystone.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.13-Spaceships Kit 1.0/Interiors/P_Command_Center_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Infinity_interior_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Room_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_01_B.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_02.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_02_B.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_03.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_03_B.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_04.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Props/P_Room_Space_Station_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Legos examples/For Noobs/P_Corridor_Large_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Console_Group_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Big_Radar_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Computer_Server_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Computer_Server_02.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Computer_Server_03.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Computer_Server_04.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Desktop_Complex_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Desktop_Computer_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_TV_Big_Screen_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Tube_Glass_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Health_Pod_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Tube_Pod_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Tube_Pod_02.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Props/P_Holo_Table_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Props/P_Holo_Table_03.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Props/P_Cockpit_Tech_03_Rev_D.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Fx/P_Holo_Circle_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Arch_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Grid_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Roof_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Roof_02.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Wall_Case_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Wall_Computer_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Wall_Pipes_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Wall_Pipes_02.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Wall_Tv_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Reactor_ColdFusion_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Cryo_Pod_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Cryo_Pod_02.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Cryo_Pod_03.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Cryo_Pod_Base_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Interior_Roof_Light_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Interior_Stair_Circular_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Meta_Beam_Circle_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.15-New Mars Terrain/Props/P_Crane_Base_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.15-New Mars Terrain/Props/P_Crane_Full_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.15-New Mars Terrain/Props/P_Crane_Top_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.05-Spaceship Akorn/Props/P_Cockpit_Tech_02_Panels_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Screen_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Screen_02.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Screen_Angle_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Full_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Circular_Screen_02.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Interior_Sign_03.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Interior_Sign_05.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Rectangular_Screen_03.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Button_Code_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.08-Spaceship Infinity_R1/Spaceship/P_Spaceship_Infinity_Mark_1_FlyMode.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Fx/P_Holo_Ring_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Fx/P_Holo_Screen_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Fx/P_Holo_Target_04.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Fx/P_Holo_Window_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Props/P_Articulated_TV_Screen_01.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Props/P_Articulated_TV_Screen_02.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Spaceship/P_Spaceship_Infinity_Mark_1_OrbitMode.prefab",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Space_Stuff/P_Asteroid_Field_Small.prefab"
        };

        public static readonly string[] RequiredMaterialPaths =
        {
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Floor.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_03_ID.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_03_ID_LightBlue.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_03_ID_LightGreen.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_03_ID_LightRed.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_07_ID.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_07_ID_HalfLight.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_13_ID.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_13_ID_LightGreen.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_13_ID_LightRed.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_18_ID.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_20_ID.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_20_ID_Decals_White.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Glass.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Glass_Blue.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/ForceField_01.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/ForceField_02.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/HUD_Visor_01.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Rectangular_Screen_A.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Rectangular_Screen_B.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Rectangular_Screen_C.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Circular_Screen_A.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Circular_Screen_B.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Computer_01.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Computer_03.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Computer_Target_01_Blue.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Computer_Target_01_Orange.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Computer_Target_01_Yellow.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Stargate_Warp.mat",
            "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Stargate_Warp_Green.mat"
        };

        [SerializeField] private PrefabEntry[] prefabEntries = Array.Empty<PrefabEntry>();
        [SerializeField] private MaterialEntry[] materialEntries = Array.Empty<MaterialEntry>();

        private static HapaShipKitRuntimeLibrary cachedLibrary;
        private Dictionary<string, GameObject> prefabsByPath;
        private Dictionary<string, Material> materialsByPath;

        public int BoundPrefabCount => prefabEntries?.Length ?? 0;
        public int BoundMaterialCount => materialEntries?.Length ?? 0;

        public static GameObject LoadPrefab(string assetPath)
        {
            if (string.IsNullOrWhiteSpace(assetPath))
            {
                return null;
            }

            var library = FindLibrary();
            return library != null ? library.Resolve(assetPath) : null;
        }

        public static Material LoadMaterial(string assetPath)
        {
            if (string.IsNullOrWhiteSpace(assetPath))
            {
                return null;
            }

            var library = FindLibrary();
            return library != null ? library.ResolveMaterial(assetPath) : null;
        }

        public GameObject Resolve(string assetPath)
        {
            EnsureCache();
            return prefabsByPath != null && prefabsByPath.TryGetValue(assetPath, out var prefab)
                ? prefab
                : null;
        }

        public Material ResolveMaterial(string assetPath)
        {
            EnsureCache();
            return materialsByPath != null && materialsByPath.TryGetValue(assetPath, out var material)
                ? material
                : null;
        }

#if UNITY_EDITOR
        public void SetPrefabEntriesForEditor(PrefabEntry[] entries)
        {
            prefabEntries = entries ?? Array.Empty<PrefabEntry>();
            prefabsByPath = null;
        }

        public void SetMaterialEntriesForEditor(MaterialEntry[] entries)
        {
            materialEntries = entries ?? Array.Empty<MaterialEntry>();
            materialsByPath = null;
        }
#endif

        private void OnEnable()
        {
            cachedLibrary = this;
        }

        private void OnDisable()
        {
            if (cachedLibrary == this)
            {
                cachedLibrary = null;
            }
        }

        private static HapaShipKitRuntimeLibrary FindLibrary()
        {
            if (cachedLibrary != null)
            {
                return cachedLibrary;
            }

            cachedLibrary = UnityEngine.Object.FindAnyObjectByType<HapaShipKitRuntimeLibrary>(FindObjectsInactive.Include);
            return cachedLibrary;
        }

        private void EnsureCache()
        {
            if (prefabsByPath == null)
            {
                prefabsByPath = new Dictionary<string, GameObject>(StringComparer.Ordinal);
                if (prefabEntries != null)
                {
                    for (var i = 0; i < prefabEntries.Length; i++)
                    {
                        var entry = prefabEntries[i];
                        if (entry == null || string.IsNullOrWhiteSpace(entry.assetPath) || entry.prefab == null)
                        {
                            continue;
                        }

                        prefabsByPath[entry.assetPath] = entry.prefab;
                    }
                }
            }

            if (materialsByPath != null)
            {
                return;
            }

            materialsByPath = new Dictionary<string, Material>(StringComparer.Ordinal);
            if (materialEntries == null)
            {
                return;
            }

            for (var i = 0; i < materialEntries.Length; i++)
            {
                var entry = materialEntries[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.assetPath) || entry.material == null)
                {
                    continue;
                }

                materialsByPath[entry.assetPath] = entry.material;
            }
        }
    }
}
