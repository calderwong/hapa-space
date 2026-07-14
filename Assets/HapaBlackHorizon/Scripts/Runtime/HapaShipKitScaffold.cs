using System;
using System.Collections.Generic;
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
        private const float RuntimeRendererOutlierAxisLimit = 90f;

        private const string Akorn = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.05-Spaceship Akorn/Spaceship/P_Spaceship_Akorn_Mark_2.prefab";
        private const string Ptolemy = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Spaceship/P_Station UNC Ptolemy.prefab";
        private const string Walkyrie = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.07-Spaceship Walkyrie/Spaceship/P_Spaceship_Walkyrie_Mark_1.prefab";
        private const string Constellation = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.11-Spaceship Constellation_R1/P_Spaceship_Constellation_Mark_1_FlyMode.prefab";
        private const string Falabella = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.12-Spaceship Falabella & Magellan R1/Spaceship/P_Spaceship_Falabella_FlyMode.prefab";
        private const string Isabella = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.13-Spaceships Kit 1.0/Spaceship/P_Spaceship_Isabella_Mark_1.prefab";
        private const string Lullaby = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.13-Spaceships Kit 1.0/Spaceship/P_Spaceship_Lullaby_Mark_1.prefab";
        private const string Aquila = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.16-Spaceship Aquila/Spaceship/P_Spaceship_Aquila_Mark_1.prefab";
        private const string InfinityFlyMode = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.08-Spaceship Infinity_R1/Spaceship/P_Spaceship_Infinity_Mark_1_FlyMode.prefab";
        private const string InfinityOrbitMode = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Spaceship/P_Spaceship_Infinity_Mark_1_OrbitMode.prefab";
        private const string TelemetryAwacs = "Assets/HapaBlackHorizon/Prefabs/Generated/BH_GeneratedShip_hapa_telemetry_node_AWACS.prefab";
        private const string SpaceBaseModule01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Props/P_Space_Base_Module_01.prefab";
        private const string SpaceBaseModule01B = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Props/P_Space_Base_Module_01_B.prefab";
        private const string SpaceBaseModule01C = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Props/P_Space_Base_Module_01_C.prefab";
        private const string ComStationA = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Legos examples/For Pros/P_Base_ComStation_A.prefab";
        private const string RadarStationA = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Legos examples/For Pros/P_Base_RadarStation_A.prefab";
        private const string BigBaseMilitary01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.16-Spaceship Aquila/Props/P_Big_Base_Military_01.prefab";
        private const string Stargate01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.12-Spaceship Falabella & Magellan R1/Spaceship/P_Stargate_01.prefab";
        private const string Stargate04 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Stargate_04.prefab";
        private const string KitFrigateWalkyrie = "Assets/HapaBlackHorizon/Prefabs/KitLibrary/hull/BH_KitModule_ship_frigate_walkyrie.prefab";
        private const string KitRunnerAkorn = "Assets/HapaBlackHorizon/Prefabs/KitLibrary/hull/BH_KitModule_ship_runner_akorn.prefab";
        private const string KitScoutOblivionDrone = "Assets/HapaBlackHorizon/Prefabs/KitLibrary/hull/BH_KitModule_ship_scout_oblivion_drone.prefab";
        private const string KitStationCorePtolemy = "Assets/HapaBlackHorizon/Prefabs/KitLibrary/hull/BH_KitModule_station_core_ptolemy.prefab";
        private const string KitCrystalKeystone = "Assets/HapaBlackHorizon/Prefabs/KitLibrary/artifact/BH_KitModule_artifact_crystal_keystone.prefab";

        public const string ShowcasePtolemyStation = Ptolemy;
        public const string ShowcaseSpaceBaseModule01 = SpaceBaseModule01;
        public const string ShowcaseSpaceBaseModule01B = SpaceBaseModule01B;
        public const string ShowcaseSpaceBaseModule01C = SpaceBaseModule01C;
        public const string ShowcaseComStationA = ComStationA;
        public const string ShowcaseRadarStationA = RadarStationA;
        public const string ShowcaseBigBaseMilitary01 = BigBaseMilitary01;
        public const string ShowcaseStargate01 = Stargate01;
        public const string ShowcaseStargate04 = Stargate04;
        public const string ShowcaseInfinityOrbitMode = InfinityOrbitMode;
        public const string ShowcaseHoloRing = HoloRing;
        public const string ShowcaseHoloScreen = HoloScreen;
        public const string ShowcaseAsteroidFieldSmall = AsteroidFieldSmall;

        private const string CommandCenter = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.13-Spaceships Kit 1.0/Interiors/P_Command_Center_01.prefab";
        private const string InfinityInterior = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Infinity_interior_01.prefab";
        private const string InteriorRoom = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Room_01.prefab";
        private const string InteriorModule01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_01.prefab";
        private const string InteriorModule01B = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_01_B.prefab";
        private const string InteriorModule02 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_02.prefab";
        private const string InteriorModule02B = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_02_B.prefab";
        private const string InteriorModule03 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_03.prefab";
        private const string InteriorModule03B = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_03_B.prefab";
        private const string InteriorModule04 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Interiors/P_Interior_Module_04.prefab";
        private const string StationRoom = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.06-Station Ptolemy/Props/P_Room_Space_Station_01.prefab";
        private const string Corridor = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Legos examples/For Noobs/P_Corridor_Large_01.prefab";
        private const string ConsoleGroup = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Console_Group_01.prefab";
        private const string Radar = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Big_Radar_01.prefab";
        private const string ComputerServer01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Computer_Server_01.prefab";
        private const string ComputerServer02 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Computer_Server_02.prefab";
        private const string ComputerServer03 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Computer_Server_03.prefab";
        private const string ComputerServer04 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Computer_Server_04.prefab";
        private const string DesktopComplex = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Desktop_Complex_01.prefab";
        private const string DesktopComputer01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Desktop_Computer_01.prefab";
        private const string TvBigScreen = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_TV_Big_Screen_01.prefab";
        private const string TubeGlass = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Tube_Glass_01.prefab";
        private const string HealthPod01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Health_Pod_01.prefab";
        private const string TubePod01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Tube_Pod_01.prefab";
        private const string TubePod02 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Machines & Computers/P_Tube_Pod_02.prefab";
        private const string HoloTable = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Props/P_Holo_Table_01.prefab";
        private const string HoloTable03 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Props/P_Holo_Table_03.prefab";
        private const string CockpitTechRevD = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Props/P_Cockpit_Tech_03_Rev_D.prefab";
        private const string HoloCircle = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Fx/P_Holo_Circle_01.prefab";
        private const string HoloRing = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Fx/P_Holo_Ring_01.prefab";
        private const string HoloScreen = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Fx/P_Holo_Screen_01.prefab";
        private const string HoloTarget = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Fx/P_Holo_Target_04.prefab";
        private const string HoloWindow = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Fx/P_Holo_Window_01.prefab";
        private const string ArticulatedTv01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Props/P_Articulated_TV_Screen_01.prefab";
        private const string ArticulatedTv02 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.09-Spaceship Infinity_R2/Props/P_Articulated_TV_Screen_02.prefab";
        private const string InteriorArch01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Arch_01.prefab";
        private const string InteriorGrid01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Grid_01.prefab";
        private const string InteriorRoof01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Roof_01.prefab";
        private const string InteriorRoof02 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Roof_02.prefab";
        private const string InteriorWallCase01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Wall_Case_01.prefab";
        private const string InteriorWallComputer01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Wall_Computer_01.prefab";
        private const string InteriorWallPipes01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Wall_Pipes_01.prefab";
        private const string InteriorWallPipes02 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Wall_Pipes_02.prefab";
        private const string InteriorWallTv01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Build/P_Interior_Wall_Tv_01.prefab";
        private const string Reactor = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Reactor_ColdFusion_01.prefab";
        private const string CryoPod = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Cryo_Pod_01.prefab";
        private const string CryoPod02 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Cryo_Pod_02.prefab";
        private const string CryoPod03 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Cryo_Pod_03.prefab";
        private const string CryoPodBase01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Cryo_Pod_Base_01.prefab";
        private const string CraneBase01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.15-New Mars Terrain/Props/P_Crane_Base_01.prefab";
        private const string CraneFull01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.15-New Mars Terrain/Props/P_Crane_Full_01.prefab";
        private const string CraneTop01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.15-New Mars Terrain/Props/P_Crane_Top_01.prefab";
        private const string Container01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.00-First build/Props/P_Container_01.prefab";
        private const string Container02 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.00-First build/Props/P_Container_02.prefab";
        private const string Screen = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Screen_01.prefab";
        private const string Screen02 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Screen_02.prefab";
        private const string ScreenAngle = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Screen_Angle_01.prefab";
        private const string PanelFull = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Full_01.prefab";
        private const string PanelCircularScreen02 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Circular_Screen_02.prefab";
        private const string PanelInteriorSign03 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Interior_Sign_03.prefab";
        private const string PanelInteriorSign05 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Interior_Sign_05.prefab";
        private const string PanelRectangularScreen03 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Rectangular_Screen_03.prefab";
        private const string PanelButtonCode = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Panels/P_Panel_Button_Code_01.prefab";
        private const string InteriorRoofLight = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Interior_Roof_Light_01.prefab";
        private const string InteriorStairCircular01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Interior_Stair_Circular_01.prefab";
        private const string MetaBeamCircle = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Props/P_Meta_Beam_Circle_01.prefab";
        private const string AkornCockpitPanels = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.05-Spaceship Akorn/Props/P_Cockpit_Tech_02_Panels_01.prefab";
        private const string AsteroidFieldSmall = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Prefabs/Props/Update 1.10-Spaceship Infinity_R3/Space_Stuff/P_Asteroid_Field_Small.prefab";
        private const string KitMaterialFloor = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Floor.mat";
        private const string KitMaterialWall03 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_03_ID.mat";
        private const string KitMaterialWall03Blue = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_03_ID_LightBlue.mat";
        private const string KitMaterialWall03Green = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_03_ID_LightGreen.mat";
        private const string KitMaterialWall03Red = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_03_ID_LightRed.mat";
        private const string KitMaterialWall07 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_07_ID.mat";
        private const string KitMaterialWall07HalfLight = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_07_ID_HalfLight.mat";
        private const string KitMaterialWall13 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_13_ID.mat";
        private const string KitMaterialWall13Green = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_13_ID_LightGreen.mat";
        private const string KitMaterialWall13Red = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_13_ID_LightRed.mat";
        private const string KitMaterialWall18 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_18_ID.mat";
        private const string KitMaterialWall20 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_20_ID.mat";
        private const string KitMaterialWall20Decals = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Wall_Atlas_20_ID_Decals_White.mat";
        private const string KitMaterialGlass = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Glass.mat";
        private const string KitMaterialGlassBlue = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Glass_Blue.mat";
        private const string KitMaterialForceField01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/ForceField_01.mat";
        private const string KitMaterialForceField02 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/ForceField_02.mat";
        private const string KitMaterialHudVisor = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/HUD_Visor_01.mat";
        private const string KitMaterialRectangularScreenA = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Rectangular_Screen_A.mat";
        private const string KitMaterialRectangularScreenB = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Rectangular_Screen_B.mat";
        private const string KitMaterialRectangularScreenC = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Rectangular_Screen_C.mat";
        private const string KitMaterialCircularScreenA = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Circular_Screen_A.mat";
        private const string KitMaterialCircularScreenB = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Circular_Screen_B.mat";
        private const string KitMaterialComputer01 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Computer_01.mat";
        private const string KitMaterialComputer03 = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Computer_03.mat";
        private const string KitMaterialTargetBlue = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Computer_Target_01_Blue.mat";
        private const string KitMaterialTargetOrange = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Computer_Target_01_Orange.mat";
        private const string KitMaterialTargetYellow = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Computer_Target_01_Yellow.mat";
        private const string KitMaterialStargateWarp = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Stargate_Warp.mat";
        private const string KitMaterialStargateWarpGreen = "Assets/Creepy_Cat/3D Scifi Kit Vol 3/Meshes/Materials/Stargate_Warp_Green.mat";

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
            var rendererTrim = LimitRendererComplexity(instance, ResolveExteriorRendererBudget(node));
            var accentCount = BuildExteriorAccentProps(visualRoot, node);
            Debug.Log($"[Hapa Black Horizon] Using kit exterior '{prefab.name}' for {node?.id ?? shipClass}; promoted accents: {accentCount}; renderers kept {rendererTrim.kept}/{rendererTrim.total}.");
            return true;
        }

        public static bool TryBuildShowcasePrefab(
            Transform parent,
            string assetPath,
            string instanceName,
            float targetLargestAxis,
            Vector3 localPosition,
            Vector3 localEuler)
        {
            var prefab = LoadPrefab(assetPath);
            if (prefab == null)
            {
                Debug.LogWarning($"[Hapa Black Horizon] Showcase prefab was not available at runtime: {assetPath}.");
                return false;
            }

            var instance = InstantiatePrefab(prefab, parent, instanceName);
            if (instance == null)
            {
                return false;
            }

            RemoveRuntimeConflicts(instance);
            FitToBounds(instance.transform, targetLargestAxis, Vector3.zero);
            LimitRendererComplexity(instance, 72);
            instance.transform.localPosition = localPosition;
            instance.transform.localRotation = Quaternion.Euler(localEuler);
            Debug.Log($"[Hapa Black Horizon] Using showcase kit asset '{prefab.name}' as {instanceName}.");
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
            var kitInstanceCount = 0;
            for (var i = 0; i < roomCount; i++)
            {
                var roomName = rooms[Mathf.Min(i, rooms.Length - 1)];
                var z = i * 8.5f;
                kitInstanceCount += CreateRoom(interiorRoot, node, roomName, i, new Vector3(0f, 0f, z), accentColor);

                if (i < roomCount - 1)
                {
                    kitInstanceCount += CreateCorridor(interiorRoot, i, new Vector3(0f, 0f, z + 4.25f), accentColor);
                }
            }

            CreateInteriorOverviewLabel(interiorRoot, node, accentColor);
            interiorRoot.gameObject.SetActive(false);
            Debug.Log($"[Hapa Black Horizon] Using kit interior for {node?.id ?? "ship"} with {roomCount} rooms and {kitInstanceCount} kit prefabs.");
            return true;
        }

        private static int CreateRoom(Transform root, FleetNode node, string roomName, int index, Vector3 localPosition, Color accentColor)
        {
            var kitInstanceCount = 0;
            var room = new GameObject($"BH_Room_{index:00}_{SanitizeName(roomName)}");
            room.transform.SetParent(root, false);
            room.transform.localPosition = localPosition;

            var prefab = LoadPrefab(ResolveRoomPrefab(node, roomName, index));
            var module = InstantiatePrefab(prefab, room.transform, "_KitRoomModule");
            if (module != null)
            {
                kitInstanceCount++;
                RemoveRuntimeConflicts(module);
                FitToBounds(module.transform, index == 0 ? 7.15f : 6.8f, Vector3.zero);
                LimitRendererComplexity(module, ResolveInteriorRendererBudget(node, roomName, index));
            }

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "BH_WalkableFloorCollider";
            floor.transform.SetParent(room.transform, false);
            floor.transform.localPosition = new Vector3(0f, -0.12f, 0f);
            floor.transform.localScale = new Vector3(7.2f, 0.18f, 6.4f);
            AssignMaterial(floor, CreatePrimitiveMaterial(CreateInteriorKitMaterial(
                "Walkable Deck " + index.ToString("00"),
                ResolveInteriorMaterialSource(node, index, InteriorSurfaceRole.Floor),
                new Color(0.025f, 0.04f, 0.06f),
                accentColor * 0.35f,
                accentColor,
                0.05f,
                ResolveInteriorMaterialAsset(node, index, InteriorSurfaceRole.Floor)), floor.transform.localScale));
            DisableCollider(floor);

            CreatePlayableRoomShell(room.transform, node, index, accentColor);

            var marker = room.AddComponent<HapaShipInteriorRoom>();
            marker.Configure(node?.id, roomName, ResolveDutyHint(node, index));

            var skipShowcaseProp = index == 0 && (IsJanusGatewayNode(node) || IsOverwatchNode(node) || IsQuestNode(node) || IsAholoNode(node) || IsMediaNode(node));
            var prop = skipShowcaseProp ? null : LoadPrefab(ResolveRoomProp(node, roomName));
            var propInstance = InstantiatePrefab(prop, room.transform, "_RoomControlProp");
            if (propInstance != null)
            {
                kitInstanceCount++;
                RemoveRuntimeConflicts(propInstance);
                FitToBounds(propInstance.transform, 1.6f, new Vector3(0f, 0.9f, 1.8f));
                LimitRendererComplexity(propInstance, 16);
            }

            if (index == 0)
            {
                CreateRoomReadabilityLights(room.transform, index, accentColor);
                CreatePanelBank(room.transform, node, accentColor);
                CreateShowcaseInteriorSetDressing(room.transform, node, accentColor);
            }

            CreateRoomLabel(room.transform, roomName, ResolveDutyHint(node, index), accentColor);
            return kitInstanceCount;
        }

        private static int CreateCorridor(Transform root, int index, Vector3 localPosition, Color accentColor)
        {
            var corridorObject = new GameObject($"BH_Corridor_{index:00}_{index + 1:00}");
            corridorObject.transform.SetParent(root, false);
            corridorObject.transform.localPosition = localPosition;

            var corridor = InstantiatePrefab(LoadPrefab(Corridor), corridorObject.transform, "_KitCorridor");
            var kitInstanceCount = 0;
            if (corridor != null)
            {
                kitInstanceCount++;
                RemoveRuntimeConflicts(corridor);
                FitToBounds(corridor.transform, 4.2f, Vector3.zero);
                LimitRendererComplexity(corridor, 24);
            }

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "BH_WalkableCorridorCollider";
            floor.transform.SetParent(corridorObject.transform, false);
            floor.transform.localPosition = Vector3.zero;
            floor.transform.localScale = new Vector3(3.3f, 0.14f, 4.1f);
            AssignMaterial(floor, CreatePrimitiveMaterial(CreateInteriorKitMaterial(
                "Walkable Corridor " + index.ToString("00"),
                Corridor,
                new Color(0.02f, 0.03f, 0.045f),
                accentColor * 0.25f,
                accentColor,
                0.04f,
                KitMaterialFloor), floor.transform.localScale));
            return kitInstanceCount;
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

        private static void CreatePlayableRoomShell(Transform parent, FleetNode node, int index, Color accentColor)
        {
            var wallMaterial = CreateInteriorKitMaterial(
                "Interior Wall " + index.ToString("00"),
                ResolveInteriorMaterialSource(node, index, InteriorSurfaceRole.Wall),
                new Color(0.035f, 0.048f, 0.066f),
                accentColor * 0.08f,
                accentColor,
                0.08f,
                ResolveInteriorMaterialAsset(node, index, InteriorSurfaceRole.Wall));
            var trimMaterial = CreateInteriorKitMaterial(
                "Interior Trim " + index.ToString("00"),
                ResolveInteriorMaterialSource(node, index, InteriorSurfaceRole.Trim),
                Color.Lerp(new Color(0.02f, 0.03f, 0.045f), accentColor, 0.22f),
                accentColor * 0.65f,
                accentColor,
                0.18f,
                ResolveInteriorMaterialAsset(node, index, InteriorSurfaceRole.Trim));
            var warmMaterial = CreateInteriorKitMaterial(
                "Interior Warm Utility " + index.ToString("00"),
                ConsoleGroup,
                new Color(0.13f, 0.09f, 0.065f),
                new Color(1f, 0.55f, 0.22f) * 0.35f,
                new Color(1f, 0.7f, 0.32f),
                0.1f,
                KitMaterialTargetOrange);

            CreateShellPart(parent, "BH_PlayableInterior_BackWall", new Vector3(0f, 1.34f, -3.18f), new Vector3(7.55f, 2.72f, 0.12f), wallMaterial);
            CreateShellPart(parent, "BH_PlayableInterior_LeftWall", new Vector3(-3.72f, 1.34f, 0f), new Vector3(0.12f, 2.72f, 6.35f), wallMaterial);
            CreateShellPart(parent, "BH_PlayableInterior_RightWall", new Vector3(3.72f, 1.34f, 0f), new Vector3(0.12f, 2.72f, 6.35f), wallMaterial);
            CreateShellPart(parent, "BH_PlayableInterior_Ceiling", new Vector3(0f, 2.72f, 0f), new Vector3(7.55f, 0.1f, 6.35f), wallMaterial);
            CreateShellPart(parent, "BH_PlayableInterior_WindowBand", new Vector3(0f, 1.92f, -3.25f), new Vector3(5.85f, 0.42f, 0.08f), trimMaterial);
            CreateShellPart(parent, "BH_PlayableInterior_DashRail", new Vector3(0f, 0.62f, -2.88f), new Vector3(5.85f, 0.12f, 0.18f), trimMaterial);
            CreateShellPart(parent, "BH_PlayableInterior_LeftLightRail", new Vector3(-3.58f, 2.18f, 0f), new Vector3(0.08f, 0.08f, 5.2f), trimMaterial);
            CreateShellPart(parent, "BH_PlayableInterior_RightLightRail", new Vector3(3.58f, 2.18f, 0f), new Vector3(0.08f, 0.08f, 5.2f), trimMaterial);
            var showcaseRoom = index == 0 && (IsJanusGatewayNode(node) || IsOverwatchNode(node) || IsQuestNode(node) || IsAholoNode(node));
            var columnX = showcaseRoom ? 3.46f : 2.9f;
            CreateShellPart(parent, "BH_PlayableInterior_UtilityColumn", new Vector3(columnX, 1.18f, -2.74f), new Vector3(0.32f, 2.05f, 0.24f), warmMaterial);
            CreateShellPart(parent, "BH_PlayableInterior_PortColumn", new Vector3(-columnX, 1.18f, -2.74f), new Vector3(0.32f, 2.05f, 0.24f), warmMaterial);
        }

        private enum InteriorSurfaceRole
        {
            Wall,
            Floor,
            Trim
        }

        private static void CreateShowcaseInteriorSetDressing(Transform parent, FleetNode node, Color accentColor)
        {
            if (parent == null || node == null)
            {
                return;
            }

            var nodeId = (node.id ?? string.Empty).ToLowerInvariant();
            var root = new GameObject("BH9_ShowcaseKitInteriorDressing").transform;
            root.SetParent(parent, false);

            AddInteriorKitProp(root, InteriorRoofLight, "BH9_InteriorKit_TexturedRoofLight", 2.35f, new Vector3(0f, 2.52f, -0.78f), new Vector3(0f, 180f, 0f), 12);
            AddInteriorKitProp(root, InteriorRoof01, "BH9_InteriorKit_RoofRibForward", 2.85f, new Vector3(0f, 2.56f, -1.78f), new Vector3(0f, 180f, 0f), 14);
            AddInteriorKitProp(root, InteriorRoof02, "BH9_InteriorKit_RoofRibAft", 2.65f, new Vector3(0f, 2.56f, 0.82f), new Vector3(0f, 0f, 0f), 14);
            AddInteriorKitProp(root, InteriorArch01, "BH9_InteriorKit_TexturedAirlockArch", 3.35f, new Vector3(0f, 1.32f, 2.42f), new Vector3(0f, 180f, 0f), 18);
            AddInteriorKitProp(root, InteriorGrid01, "BH9_InteriorKit_TexturedDeckGrid", 2.45f, new Vector3(0f, 0.1f, -0.08f), new Vector3(0f, 0f, 0f), 12);
            AddInteriorKitProp(root, InteriorWallComputer01, "BH9_InteriorKit_BackWallComputer", 1.56f, new Vector3(-1.55f, 1.42f, -3.05f), new Vector3(0f, 180f, 0f), 16);
            AddInteriorKitProp(root, InteriorWallPipes01, "BH9_InteriorKit_BackWallPipes", 1.48f, new Vector3(1.55f, 1.38f, -3.05f), new Vector3(0f, 180f, 0f), 14);
            AddInteriorKitProp(root, PanelFull, "BH9_InteriorKit_FullPanelBackplane", 1.52f, new Vector3(0f, 1.5f, -2.96f), new Vector3(0f, 180f, 0f), 20);
            AddInteriorKitProp(root, AkornCockpitPanels, "BH9_InteriorKit_CockpitControlBank", 1.18f, new Vector3(0f, 0.72f, -2.18f), new Vector3(0f, 180f, 0f), 18);
            AddInteriorKitProp(root, ConsoleGroup, "BH9_InteriorKit_Console_Port", 1.05f, new Vector3(-3.06f, 0.72f, -1.12f), new Vector3(0f, 72f, 0f), 20);
            AddInteriorKitProp(root, ConsoleGroup, "BH9_InteriorKit_Console_Starboard", 1.05f, new Vector3(3.06f, 0.72f, -1.12f), new Vector3(0f, -72f, 0f), 20);

            if (nodeId.Contains("lore"))
            {
                AddInteriorKitProp(root, ComputerServer01, "BH9_Lore_Kit_SourceServer_Port", 1.38f, new Vector3(-2.92f, 1.08f, -2.08f), new Vector3(0f, 24f, 0f), 18);
                AddInteriorKitProp(root, ComputerServer02, "BH9_Lore_Kit_SourceServer_Starboard", 1.38f, new Vector3(2.92f, 1.08f, -2.08f), new Vector3(0f, -24f, 0f), 18);
                AddInteriorKitProp(root, ComputerServer03, "BH9_Lore_Kit_CanonServer_PortAft", 1.16f, new Vector3(-3.03f, 1.02f, 1.34f), new Vector3(0f, 84f, 0f), 14);
                AddInteriorKitProp(root, ComputerServer04, "BH9_Lore_Kit_CanonServer_StarboardAft", 1.16f, new Vector3(3.03f, 1.02f, 1.34f), new Vector3(0f, -84f, 0f), 14);
                AddInteriorKitProp(root, TubeGlass, "BH9_Lore_Kit_ProvenanceCore", 1.14f, new Vector3(0f, 1.05f, 0.64f), new Vector3(0f, 0f, 0f), 14);
                AddInteriorKitProp(root, TubePod01, "BH9_Lore_Kit_CanonVaultPod", 1.18f, new Vector3(-1.05f, 0.95f, 0.68f), new Vector3(0f, 12f, 0f), 14);
                AddInteriorKitProp(root, TubePod02, "BH9_Lore_Kit_InferenceVaultPod", 1.18f, new Vector3(1.05f, 0.95f, 0.68f), new Vector3(0f, -12f, 0f), 14);
                AddInteriorKitProp(root, HoloTable03, "BH9_Lore_Kit_IndexHoloTable", 1.3f, new Vector3(0f, 0.6f, -0.52f), new Vector3(0f, 180f, 0f), 18);
                AddInteriorKitProp(root, InteriorWallCase01, "BH9_Lore_Kit_ArchiveWallCase", 1.38f, new Vector3(0f, 1.32f, -3.08f), new Vector3(0f, 180f, 0f), 14);
                AddInteriorKitProp(root, InteriorWallTv01, "BH9_Lore_Kit_TruthReviewWall", 1.34f, new Vector3(0f, 1.52f, 1.62f), new Vector3(0f, 180f, 0f), 14);
                AddInteriorKitProp(root, InteriorWallPipes02, "BH9_Lore_Kit_SourceConduitWall", 1.24f, new Vector3(-3.12f, 1.34f, 0.12f), new Vector3(0f, 86f, 0f), 12);
                AddInteriorKitProp(root, PanelRectangularScreen03, "BH9_Lore_Kit_CitationScreen", 1.02f, new Vector3(2.96f, 1.48f, 0.42f), new Vector3(0f, -72f, 0f), 14);
                AddInteriorKitProp(root, PanelCircularScreen02, "BH9_Lore_Kit_CanonRoundScreen", 0.86f, new Vector3(-2.98f, 1.48f, 0.42f), new Vector3(0f, 72f, 0f), 12);
                AddInteriorKitProp(root, PanelButtonCode, "BH9_Lore_Kit_SourceReviewConsole", 0.88f, new Vector3(-2.96f, 1.1f, 0.42f), new Vector3(0f, 72f, 0f), 14);
                AddInteriorKitProp(root, PanelInteriorSign03, "BH9_Lore_Kit_ProvenanceSign", 0.62f, new Vector3(-1.24f, 1.94f, -2.96f), new Vector3(0f, 180f, 0f), 8);
                AddInteriorKitProp(root, PanelInteriorSign05, "BH9_Lore_Kit_CanonSign", 0.62f, new Vector3(1.24f, 1.94f, -2.96f), new Vector3(0f, 180f, 0f), 8);
                AddInteriorKitProp(root, DesktopComputer01, "BH9_Lore_Kit_LibrarianTerminal", 0.78f, new Vector3(0f, 0.82f, -1.72f), new Vector3(0f, 180f, 0f), 10);
                CreateLoreInteriorArchiveShelves(root, accentColor);
                return;
            }

            if (nodeId.Contains("avatar"))
            {
                AddInteriorKitProp(root, TubeGlass, "BH9_Avatar_Kit_DisplayTube_Textured", 0.62f, new Vector3(0f, 0.96f, -1.32f), Vector3.zero, 12);
                AddInteriorKitProp(root, TubePod01, "BH9_Avatar_Kit_DisplayTubeCore_Textured", 0.56f, new Vector3(0f, 0.75f, -1.2f), new Vector3(0f, 180f, 0f), 10);
                AddInteriorKitProp(root, CryoPod, "BH9_Avatar_Kit_PrimeIdentityPod_Textured", 0.94f, new Vector3(-0.96f, 0.76f, -0.34f), new Vector3(0f, 156f, 0f), 12);
                AddInteriorKitProp(root, CryoPodBase01, "BH9_Avatar_Kit_PodBase_Textured", 0.92f, new Vector3(0f, 0.36f, -0.7f), new Vector3(0f, 180f, 0f), 10);
                AddInteriorKitProp(root, CryoPod02, "BH9_Avatar_Kit_RigPodPort_Textured", 1.02f, new Vector3(-2.82f, 0.88f, -1.34f), new Vector3(0f, 60f, 0f), 12);
                AddInteriorKitProp(root, CryoPod03, "BH9_Avatar_Kit_RigPodStarboard_Textured", 1.02f, new Vector3(2.82f, 0.88f, -1.34f), new Vector3(0f, -60f, 0f), 12);
                AddInteriorKitProp(root, HealthPod01, "BH9_Avatar_Kit_EmbodimentHealthPod_Textured", 1.04f, new Vector3(0.82f, 0.82f, 0.58f), new Vector3(0f, -26f, 0f), 12);
                AddInteriorKitProp(root, HoloCircle, "BH9_Avatar_Kit_PortraitLightboxRing_Textured", 0.82f, new Vector3(0f, 1.58f, -2.42f), new Vector3(0f, 180f, 0f), 12);
                AddInteriorKitProp(root, HoloWindow, "BH9_Avatar_Kit_PortraitGlass_Textured", 1.02f, new Vector3(0f, 1.36f, -2.5f), new Vector3(0f, 180f, 0f), 12);
                AddInteriorKitProp(root, HoloTable03, "BH9_Avatar_Kit_ReviewHoloTable_Textured", 0.78f, new Vector3(0f, 0.56f, 0.18f), new Vector3(0f, 180f, 0f), 12);
                AddInteriorKitProp(root, InteriorWallCase01, "BH9_Avatar_Kit_AssetWallCase_Textured", 1.12f, new Vector3(-3.08f, 1.32f, -0.1f), new Vector3(0f, 86f, 0f), 12);
                AddInteriorKitProp(root, InteriorWallPipes02, "BH9_Avatar_Kit_RigConduitWall_Textured", 1.08f, new Vector3(3.08f, 1.32f, -0.1f), new Vector3(0f, -86f, 0f), 12);
                AddInteriorKitProp(root, PanelRectangularScreen03, "BH9_Avatar_Kit_AssetReadinessScreen_Textured", 0.92f, new Vector3(2.96f, 1.44f, 0.58f), new Vector3(0f, -72f, 0f), 14);
                AddInteriorKitProp(root, PanelCircularScreen02, "BH9_Avatar_Kit_CrewRoleRoundel_Textured", 0.74f, new Vector3(-2.96f, 1.44f, 0.58f), new Vector3(0f, 72f, 0f), 12);
                AddInteriorKitProp(root, DesktopComputer01, "BH9_Avatar_Kit_RigAssignmentTerminal_Textured", 0.52f, new Vector3(0f, 0.66f, -1.74f), new Vector3(0f, 180f, 0f), 8);
                CreateAvatarInteriorTexturedFoundryAccents(root, accentColor);
                return;
            }

            if (IsAholoNode(node))
            {
                AddInteriorKitProp(root, HoloTable03, "BH9_Aholo_Kit_CenteredSplatTable_Textured", 0.92f, new Vector3(0f, 0.54f, -0.78f), new Vector3(0f, 180f, 0f), 14);
                AddInteriorKitProp(root, HoloRing, "BH9_Aholo_Kit_ProjectionRing_Textured", 0.86f, new Vector3(0f, 1.32f, -1.94f), new Vector3(0f, 180f, 0f), 12);
                AddInteriorKitProp(root, HoloTarget, "BH9_Aholo_Kit_SplatTarget_Textured", 0.68f, new Vector3(0f, 1.54f, -1.9f), new Vector3(0f, 180f, 0f), 10);
                AddInteriorKitProp(root, HoloScreen, "BH9_Aholo_Kit_ViewerCanvas_Textured", 0.88f, new Vector3(2.92f, 1.42f, 0.46f), new Vector3(0f, -72f, 0f), 14);
                AddInteriorKitProp(root, PanelRectangularScreen03, "BH9_Aholo_Kit_SourceManifestScreen_Textured", 0.9f, new Vector3(-2.92f, 1.42f, 0.46f), new Vector3(0f, 72f, 0f), 14);
                AddInteriorKitProp(root, PanelCircularScreen02, "BH9_Aholo_Kit_LodRoundel_Textured", 0.72f, new Vector3(-2.96f, 1.32f, -1.16f), new Vector3(0f, 72f, 0f), 10);
                AddInteriorKitProp(root, PanelButtonCode, "BH9_Aholo_Kit_PublicationGate_Textured", 0.72f, new Vector3(2.96f, 1.1f, -1.16f), new Vector3(0f, -72f, 0f), 10);
                AddInteriorKitProp(root, DesktopComplex, "BH9_Aholo_Kit_ViewerConsole_Textured", 0.7f, new Vector3(0.88f, 0.72f, 0.58f), new Vector3(0f, -24f, 0f), 10);
                AddInteriorKitProp(root, InteriorWallTv01, "BH9_Aholo_Kit_EmbedWall_Textured", 1.12f, new Vector3(0f, 1.48f, 1.44f), new Vector3(0f, 180f, 0f), 12);
                AddInteriorKitProp(root, InteriorWallPipes02, "BH9_Aholo_Kit_SourceVaultConduit_Textured", 1.08f, new Vector3(-3.1f, 1.32f, -0.52f), new Vector3(0f, 86f, 0f), 12);
                CreateAholoInteriorTexturedObservatoryAccents(root, accentColor);
                return;
            }

            if (IsMediaNode(node))
            {
                AddInteriorKitProp(root, TvBigScreen, "BH9_Media_Kit_PrimePreviewWall_Textured", 1.18f, new Vector3(0f, 1.52f, -2.82f), new Vector3(0f, 180f, 0f), 18);
                AddInteriorKitProp(root, ArticulatedTv01, "BH9_Media_Kit_ClipPreviewPort_Textured", 0.72f, new Vector3(-2.94f, 1.32f, -0.72f), new Vector3(0f, 74f, 0f), 12);
                AddInteriorKitProp(root, ArticulatedTv02, "BH9_Media_Kit_StemPreviewStarboard_Textured", 0.72f, new Vector3(2.94f, 1.32f, -0.72f), new Vector3(0f, -74f, 0f), 12);
                AddInteriorKitProp(root, HoloScreen, "BH9_Media_Kit_CaptureRouteScreen_Textured", 0.9f, new Vector3(2.9f, 1.42f, 0.58f), new Vector3(0f, -72f, 0f), 14);
                AddInteriorKitProp(root, PanelRectangularScreen03, "BH9_Media_Kit_QueueStatusScreen_Textured", 0.9f, new Vector3(-2.9f, 1.42f, 0.58f), new Vector3(0f, 72f, 0f), 14);
                AddInteriorKitProp(root, PanelCircularScreen02, "BH9_Media_Kit_StemRoundel_Textured", 0.72f, new Vector3(-2.96f, 1.28f, -1.82f), new Vector3(0f, 72f, 0f), 10);
                AddInteriorKitProp(root, PanelButtonCode, "BH9_Media_Kit_PublicationGate_Textured", 0.74f, new Vector3(2.96f, 1.1f, -1.82f), new Vector3(0f, -72f, 0f), 10);
                AddInteriorKitProp(root, DesktopComplex, "BH9_Media_Kit_ProducerConsole_Textured", 0.78f, new Vector3(0f, 0.74f, 0.54f), new Vector3(0f, 180f, 0f), 10);
                AddInteriorKitProp(root, InteriorWallPipes02, "BH9_Media_Kit_RenderConduit_Textured", 1.08f, new Vector3(3.1f, 1.32f, -0.08f), new Vector3(0f, -86f, 0f), 12);
                CreateMediaInteriorTexturedStudioAccents(root, accentColor);
                return;
            }

            if (nodeId.Contains("open-tasks"))
            {
                AddInteriorKitProp(root, HoloScreen, "BH9_Quest_Kit_HoloDispatch", 1.0f, new Vector3(2.95f, 1.42f, 0.48f), new Vector3(0f, -74f, 0f), 16);
                AddInteriorKitProp(root, ScreenAngle, "BH9_Quest_Kit_ReadyTerminal", 0.88f, new Vector3(-2.95f, 1.2f, 0.5f), new Vector3(0f, 74f, 0f), 16);
                AddInteriorKitProp(root, DesktopComplex, "BH9_Quest_Kit_DispatchDesktop", 0.86f, new Vector3(-2.62f, 0.86f, -1.92f), new Vector3(0f, 52f, 0f), 12);
                CreateShellPart(root, "BH9_Quest_Kit_CapsuleRailGlow", new Vector3(0f, 0.64f, -2.14f), new Vector3(2.9f, 0.035f, 0.045f), CreateMaterial("Quest Kit Capsule Rail Glow", accentColor * 0.55f, accentColor * 1.25f));
                return;
            }

            if (nodeId.Contains("overwatch"))
            {
                AddInteriorKitProp(root, Radar, "BH9_Overwatch_Kit_RadarStation", 1.05f, new Vector3(2.95f, 1.3f, 0.54f), new Vector3(0f, -68f, 0f), 18);
                AddInteriorKitProp(root, HoloScreen, "BH9_Overwatch_Kit_BoardScreen", 1.08f, new Vector3(-2.95f, 1.36f, 0.48f), new Vector3(0f, 68f, 0f), 16);
                AddInteriorKitProp(root, TvBigScreen, "BH9_Overwatch_Kit_BigStatusScreen", 1.1f, new Vector3(0f, 1.62f, 0.62f), new Vector3(0f, 180f, 0f), 16);
                return;
            }

            if (IsJanusGatewayNode(node))
            {
                AddInteriorKitProp(root, HoloWindow, "BH9_Janus_Kit_HoloWindow_Port", 1.08f, new Vector3(-2.95f, 1.48f, 0.52f), new Vector3(0f, 72f, 0f), 16);
                AddInteriorKitProp(root, HoloRing, "BH9_Janus_Kit_GatePreview", 1.02f, new Vector3(2.95f, 1.45f, 0.54f), new Vector3(0f, -72f, 0f), 18);
                AddInteriorKitProp(root, MetaBeamCircle, "BH9_Janus_Kit_PortalFieldEmitter", 1.22f, new Vector3(0f, 1.28f, 0.62f), new Vector3(90f, 0f, 0f), 14);
                return;
            }

            AddInteriorKitProp(root, Screen, "BH9_InteriorKit_StatusScreen", 0.92f, new Vector3(2.95f, 1.28f, 0.48f), new Vector3(0f, -72f, 0f), 16);
        }

        private static void CreateLoreInteriorArchiveShelves(Transform parent, Color accentColor)
        {
            var gold = new Color(1f, 0.72f, 0.3f);
            var violet = new Color(0.72f, 0.62f, 1f);
            var cyan = new Color(0.24f, 0.95f, 1f);

            var shelfMaterial = CreateInteriorKitMaterial(
                "Lore Interior Textured Archive Shelves",
                ComputerServer01,
                new Color(0.07f, 0.055f, 0.045f),
                gold * 0.28f,
                gold,
                0.12f,
                KitMaterialWall13);
            var glassMaterial = CreateInteriorKitMaterial(
                "Lore Interior Textured Provenance Glass",
                TubeGlass,
                new Color(0.03f, 0.055f, 0.07f),
                cyan * 0.42f,
                cyan,
                0.18f,
                KitMaterialGlassBlue);
            var trimMaterial = CreateInteriorKitMaterial(
                "Lore Interior Textured Citation Trim",
                PanelFull,
                new Color(0.05f, 0.04f, 0.065f),
                violet * 0.4f,
                violet,
                0.16f,
                KitMaterialRectangularScreenC);

            for (var i = 0; i < 4; i++)
            {
                var y = 0.62f + i * 0.34f;
                var depth = i % 2 == 0 ? 0.16f : 0.11f;
                CreateShellPart(parent, "BH9_Lore_Interior_PortShelf_" + i.ToString("00"), new Vector3(-2.18f, y, -2.56f), new Vector3(1.02f, 0.075f, depth), shelfMaterial);
                CreateShellPart(parent, "BH9_Lore_Interior_StarboardShelf_" + i.ToString("00"), new Vector3(2.18f, y, -2.56f), new Vector3(1.02f, 0.075f, depth), shelfMaterial);
            }

            CreateShellPart(parent, "BH9_Lore_Interior_SourceFloorInlay", new Vector3(0f, 0.022f, -0.54f), new Vector3(2.4f, 0.026f, 1.46f), glassMaterial);
            CreateShellPart(parent, "BH9_Lore_Interior_ProvenanceSpine", new Vector3(0f, 1.36f, -2.62f), new Vector3(0.1f, 1.62f, 0.08f), trimMaterial);
            CreateGatewayRing(parent, "BH9_Lore_Interior_CanonRing", new Vector3(0f, 1.36f, -2.67f), 0.92f, 96, 0.022f, trimMaterial);
        }

        private static void CreateAvatarInteriorTexturedFoundryAccents(Transform parent, Color accentColor)
        {
            var rose = new Color(1f, 0.48f, 0.82f);
            var cyan = new Color(0.22f, 0.98f, 1f);
            var violet = new Color(0.74f, 0.62f, 1f);

            var deckMaterial = CreateInteriorKitMaterial(
                "Avatar Interior Textured Deck Inlay",
                InteriorGrid01,
                new Color(0.028f, 0.034f, 0.04f),
                cyan * 0.24f,
                cyan,
                0.1f,
                KitMaterialFloor);
            var glassMaterial = CreateInteriorKitMaterial(
                "Avatar Interior Textured Glass Column",
                TubeGlass,
                new Color(0.024f, 0.062f, 0.074f),
                cyan * 0.5f,
                cyan,
                0.16f,
                KitMaterialGlassBlue);
            var podMaterial = CreateInteriorKitMaterial(
                "Avatar Interior Textured Pod Cradle",
                CryoPod,
                new Color(0.05f, 0.04f, 0.055f),
                rose * 0.32f,
                rose,
                0.12f,
                KitMaterialWall13Red);
            var conduitMaterial = CreateInteriorKitMaterial(
                "Avatar Interior Textured Rig Conduit",
                InteriorWallPipes02,
                new Color(0.034f, 0.042f, 0.05f),
                violet * 0.32f,
                violet,
                0.12f,
                KitMaterialWall20);
            var panelMaterial = CreateInteriorKitMaterial(
                "Avatar Interior Textured Screen Cowl",
                PanelRectangularScreen03,
                new Color(0.04f, 0.052f, 0.06f),
                Color.Lerp(accentColor, cyan, 0.55f) * 0.34f,
                cyan,
                0.14f,
                KitMaterialRectangularScreenA);
            var backplaneMaterial = CreateInteriorKitMaterial(
                "Avatar Interior Textured Foundry Backplane",
                InteriorWallComputer01,
                new Color(0.03f, 0.04f, 0.052f),
                cyan * 0.2f,
                cyan,
                0.08f,
                KitMaterialWall03Blue);
            var scanMaterial = CreateInteriorKitMaterial(
                "Avatar Interior Textured Scan Glass",
                HoloScreen,
                new Color(0.02f, 0.055f, 0.066f),
                cyan * 0.7f,
                cyan,
                0.16f,
                KitMaterialComputer03);
            var trimMaterial = CreateInteriorKitMaterial(
                "Avatar Interior Textured Foundry Trim",
                PanelFull,
                new Color(0.06f, 0.043f, 0.064f),
                rose * 0.35f,
                rose,
                0.16f,
                KitMaterialWall13Red);

            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedBackplane", new Vector3(0f, 1.28f, -2.57f), new Vector3(1.82f, 1.72f, 0.036f), backplaneMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedBackplaneTopTrim", new Vector3(0f, 2.08f, -2.6f), new Vector3(1.9f, 0.08f, 0.03f), trimMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedBackplaneBottomTrim", new Vector3(0f, 0.48f, -2.6f), new Vector3(1.9f, 0.08f, 0.03f), trimMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedScanGlass", new Vector3(0f, 1.56f, -2.64f), new Vector3(1.26f, 0.34f, 0.024f), scanMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedIdentityStrip", new Vector3(-0.58f, 0.82f, -2.64f), new Vector3(0.44f, 0.18f, 0.022f), panelMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedRigStrip", new Vector3(0.58f, 0.82f, -2.64f), new Vector3(0.44f, 0.18f, 0.022f), panelMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedDeckRunway", new Vector3(0f, 0.033f, -0.62f), new Vector3(1.34f, 0.026f, 1.78f), deckMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedPodCradle", new Vector3(-0.84f, 0.25f, -0.36f), new Vector3(0.82f, 0.07f, 0.42f), podMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedDisplayGlass_LeftRail", new Vector3(-0.33f, 1f, -1.96f), new Vector3(0.055f, 0.76f, 0.035f), glassMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedDisplayGlass_RightRail", new Vector3(0.33f, 1f, -1.96f), new Vector3(0.055f, 0.76f, 0.035f), glassMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedDisplayGlass_TopRail", new Vector3(0f, 1.36f, -1.96f), new Vector3(0.58f, 0.045f, 0.035f), glassMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedDisplayGlass_BottomRail", new Vector3(0f, 0.64f, -1.96f), new Vector3(0.58f, 0.045f, 0.035f), glassMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedScanLine", new Vector3(0f, 1.04f, -1.98f), new Vector3(0.46f, 0.026f, 0.026f), scanMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedPedestalCore", new Vector3(0f, 0.48f, -1.18f), new Vector3(0.32f, 0.18f, 0.34f), deckMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedPortConduit", new Vector3(-3.18f, 1.32f, -1.36f), new Vector3(0.06f, 1.44f, 1.78f), conduitMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedStarboardConduit", new Vector3(3.18f, 1.32f, -1.36f), new Vector3(0.06f, 1.44f, 1.78f), conduitMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedReadinessCowl", new Vector3(2.92f, 1.48f, 0.58f), new Vector3(0.06f, 0.86f, 1.36f), panelMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedCrewCowl", new Vector3(-2.92f, 1.48f, 0.58f), new Vector3(0.06f, 0.86f, 1.36f), panelMaterial);
            CreateShellPart(parent, "BH9_Avatar_Interior_TexturedRigRailGlow", new Vector3(0f, 0.29f, -1.18f), new Vector3(1.14f, 0.028f, 0.04f), CreateMaterial("Avatar Kit Rig Rail Glow", accentColor * 0.55f, accentColor * 1.35f));
            CreateGatewayRing(parent, "BH9_Avatar_Interior_TexturedGlassHalo", new Vector3(0f, 1.22f, -2.03f), 0.38f, 80, 0.014f, glassMaterial);
        }

        private static GameObject CreateShellPart(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Material material)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            AssignMaterial(part, CreatePrimitiveMaterial(material, localScale));
            DisableCollider(part);
            return part;
        }

        private static Material CreatePrimitiveMaterial(Material source, Vector3 localScale)
        {
            if (source == null)
            {
                return null;
            }

            var material = new Material(source)
            {
                name = source.name + " Tiled"
            };
            ApplyPrimitiveTextureTiling(material, localScale);
            return material;
        }

        private static void ApplyPrimitiveTextureTiling(Material material, Vector3 localScale)
        {
            if (material == null)
            {
                return;
            }

            var x = Mathf.Max(0.25f, Mathf.Abs(localScale.x));
            var y = Mathf.Max(0.25f, Mathf.Abs(localScale.y));
            var z = Mathf.Max(0.25f, Mathf.Abs(localScale.z));
            var major = Mathf.Max(x, z);
            var minor = Mathf.Max(y, Mathf.Min(x, z));
            var tiling = new Vector2(
                Mathf.Clamp(major * 0.72f, 1f, 5.5f),
                Mathf.Clamp(minor * 0.95f, 1f, 4.5f));

            ApplyTextureScale(material, "_BaseMap", tiling);
            ApplyTextureScale(material, "_MainTex", tiling);
            ApplyTextureScale(material, "_BaseColorMap", tiling);
            ApplyTextureScale(material, "_BumpMap", tiling);
            ApplyTextureScale(material, "_EmissionMap", tiling);

            if (material.HasProperty("_BumpMap") && material.GetTexture("_BumpMap") != null)
            {
                material.EnableKeyword("_NORMALMAP");
                if (material.HasProperty("_BumpScale"))
                {
                    material.SetFloat("_BumpScale", 0.82f);
                }
            }
        }

        private static void ApplyTextureScale(Material material, string propertyName, Vector2 scale)
        {
            if (material.HasProperty(propertyName) && material.GetTexture(propertyName) != null)
            {
                material.SetTextureScale(propertyName, scale);
            }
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

        private static int BuildExteriorAccentProps(Transform visualRoot, FleetNode node)
        {
            if (visualRoot == null || node == null)
            {
                return 0;
            }

            var nodeId = (node.id ?? string.Empty).ToLowerInvariant();
            var key = ((node.exteriorAssetKey ?? string.Empty) + " " + (node.visual?.kitFamily ?? string.Empty)).ToLowerInvariant();
            var count = 0;

            if (nodeId.Contains("spaceship-desktop-hijack") || key.Contains("stargate"))
            {
                count += AddExteriorProp(visualRoot, Stargate04, "BH9_Janus_Stargate_Frame", 5.4f, new Vector3(0f, 1.35f, -3.25f), new Vector3(0f, 0f, 0f));
                count += AddExteriorProp(visualRoot, HoloWindow, "BH9_Janus_Command_Window", 2.2f, new Vector3(0f, 1.75f, 2.9f), new Vector3(0f, 180f, 0f));
                CreateJanusGatewayCrown(visualRoot);
                count++;
            }

            if (nodeId.Contains("overwatch") || key.Contains("radar"))
            {
                count += AddExteriorProp(visualRoot, Radar, "BH9_Overwatch_Radar_Crown", 2.45f, new Vector3(0f, 2.35f, -0.6f), new Vector3(-18f, 0f, 0f));
                count += AddExteriorProp(visualRoot, HoloScreen, "BH9_Overwatch_Holo_Board_Projector", 1.45f, new Vector3(0f, 1.15f, 2.8f), new Vector3(0f, 180f, 0f));
                CreateOverwatchCommandArkBeacon(visualRoot);
                count++;
            }

            if (nodeId.Contains("open-tasks") || key.Contains("cargo"))
            {
                count += AddExteriorProp(visualRoot, SpaceBaseModule01B, "BH9_Quest_Relay_Cargo_Left", 1.75f, new Vector3(-2.05f, 0f, -0.4f), new Vector3(0f, 20f, 0f));
                count += AddExteriorProp(visualRoot, SpaceBaseModule01C, "BH9_Quest_Relay_Cargo_Right", 1.75f, new Vector3(2.05f, 0f, -0.4f), new Vector3(0f, -20f, 0f));
                count += AddExteriorProp(visualRoot, Container01, "BH9_Quest_TaskCapsule_Ready", 1.1f, new Vector3(-1.2f, 0.92f, 2.25f), new Vector3(0f, 12f, 0f));
                count += AddExteriorProp(visualRoot, Container02, "BH9_Quest_TaskCapsule_Blocker", 1.1f, new Vector3(1.2f, 0.92f, 2.25f), new Vector3(0f, -12f, 0f));
                CreateQuestRelayTenderRig(visualRoot);
                count++;
            }

            if (nodeId.Contains("lore") || key.Contains("archive"))
            {
                count += AddExteriorProp(visualRoot, KitStationCorePtolemy, "BH9_Lore_Archive_Core", 3.15f, new Vector3(0f, 0.18f, -2.55f), new Vector3(0f, 0f, 0f));
                count += AddExteriorProp(visualRoot, KitCrystalKeystone, "BH9_Lore_Crystal_Keystone", 1.45f, new Vector3(0f, 2.02f, 1.72f), new Vector3(0f, 0f, 0f));
                count += AddExteriorProp(visualRoot, HoloTarget, "BH9_Lore_Truth_Beacon", 1.2f, new Vector3(0f, 2.55f, 1.4f), Vector3.zero);
                count += AddExteriorProp(visualRoot, HoloWindow, "BH9_Lore_Source_Window_Port", 1.28f, new Vector3(-2.52f, 1.22f, 1.55f), new Vector3(0f, 158f, 0f));
                count += AddExteriorProp(visualRoot, HoloWindow, "BH9_Lore_Source_Window_Starboard", 1.28f, new Vector3(2.52f, 1.22f, 1.55f), new Vector3(0f, -158f, 0f));
                CreateLoreArchiveArk(visualRoot);
                count++;
            }

            if (nodeId.Contains("avatar"))
            {
                count += AddExteriorProp(visualRoot, CraneFull01, "BH9_Avatar_RigBay_Crane", 2.35f, new Vector3(-2.18f, 1.82f, -0.22f), new Vector3(0f, 24f, 0f));
                count += AddExteriorProp(visualRoot, CraneBase01, "BH9_Avatar_RigBay_CraneBase", 1.42f, new Vector3(-2.16f, 0.62f, -0.44f), new Vector3(0f, 24f, 0f));
                count += AddExteriorProp(visualRoot, CraneTop01, "BH9_Avatar_RigBay_CraneTop", 1.58f, new Vector3(2.18f, 1.94f, -0.08f), new Vector3(0f, -24f, 0f));
                count += AddExteriorProp(visualRoot, CryoPod, "BH9_Avatar_Identity_Pod_Prime", 1.52f, new Vector3(0f, 1.16f, 2.36f), new Vector3(0f, 180f, 0f));
                count += AddExteriorProp(visualRoot, CryoPod02, "BH9_Avatar_Identity_Pod_Left", 1.22f, new Vector3(-1.26f, 0.94f, 2.02f), new Vector3(0f, 158f, 0f));
                count += AddExteriorProp(visualRoot, CryoPod03, "BH9_Avatar_Identity_Pod_Right", 1.22f, new Vector3(1.26f, 0.94f, 2.02f), new Vector3(0f, -158f, 0f));
                count += AddExteriorProp(visualRoot, HealthPod01, "BH9_Avatar_Embodiment_MedBay", 1.18f, new Vector3(0f, 0.72f, -2.6f), Vector3.zero);
                count += AddExteriorProp(visualRoot, HoloCircle, "BH9_Avatar_PortraitHalo", 1.36f, new Vector3(0f, 2.46f, 2.32f), new Vector3(0f, 180f, 0f));
                count += AddExteriorProp(visualRoot, HoloWindow, "BH9_Avatar_SilhouetteWindow", 1.5f, new Vector3(0f, 1.78f, 2.78f), new Vector3(0f, 180f, 0f));
                CreateAvatarFoundryExteriorRig(visualRoot);
                count++;
            }

            if (nodeId.Contains("aholo") || key.Contains("holo"))
            {
                count += AddExteriorProp(visualRoot, HoloRing, "BH9_Aholo_ProjectionRing_Prime", 3.25f, new Vector3(0f, 1.62f, 2.72f), new Vector3(0f, 90f, 0f));
                count += AddExteriorProp(visualRoot, HoloTarget, "BH9_Aholo_SplatLock_Target", 1.25f, new Vector3(0f, 2.48f, 2.6f), new Vector3(0f, 180f, 0f));
                count += AddExteriorProp(visualRoot, HoloScreen, "BH9_Aholo_Source_Screen", 1.52f, new Vector3(0f, 1.04f, -2.72f), Vector3.zero);
                count += AddExteriorProp(visualRoot, HoloWindow, "BH9_Aholo_Port_ViewerWindow", 1.42f, new Vector3(-2.65f, 1.28f, 1.3f), new Vector3(0f, 158f, 0f));
                count += AddExteriorProp(visualRoot, HoloWindow, "BH9_Aholo_Starboard_ViewerWindow", 1.42f, new Vector3(2.65f, 1.28f, 1.3f), new Vector3(0f, -158f, 0f));
                CreateAholoObservatoryRig(visualRoot);
                count++;
            }

            if (IsMediaNode(node))
            {
                count += AddExteriorProp(visualRoot, TvBigScreen, "BH9_Media_PrimePreviewWall", 2.42f, new Vector3(0f, 1.42f, 2.86f), new Vector3(0f, 180f, 0f));
                count += AddExteriorProp(visualRoot, ArticulatedTv01, "BH9_Media_Broadcast_Left", 1.58f, new Vector3(-2.04f, 1.18f, 1.62f), new Vector3(0f, 32f, 0f));
                count += AddExteriorProp(visualRoot, ArticulatedTv02, "BH9_Media_Broadcast_Right", 1.58f, new Vector3(2.04f, 1.18f, 1.62f), new Vector3(0f, -32f, 0f));
                count += AddExteriorProp(visualRoot, HoloScreen, "BH9_Media_PromptQueue_HoloScreen", 1.42f, new Vector3(0f, 0.78f, -2.76f), Vector3.zero);
                count += AddExteriorProp(visualRoot, HoloRing, "BH9_Media_BroadcastCarrierWave", 2.28f, new Vector3(0f, 2.22f, 2.54f), new Vector3(0f, 90f, 0f));
                CreateMediaBeaconExteriorRig(visualRoot);
                count++;
            }

            if (nodeId.Contains("mlx") || key.Contains("reactor"))
            {
                count += AddExteriorProp(visualRoot, Reactor, "BH9_MLX_Reactor_Core", 2.05f, new Vector3(0f, 1.15f, -1.6f), Vector3.zero);
            }

            if (nodeId.Contains("luminastem") || key.Contains("station_core"))
            {
                count += AddExteriorProp(visualRoot, SpaceBaseModule01, "BH9_Luminastem_Module_North", 3.1f, new Vector3(0f, 0f, 4.5f), Vector3.zero);
                count += AddExteriorProp(visualRoot, SpaceBaseModule01B, "BH9_Luminastem_Module_West", 2.6f, new Vector3(-4.2f, 0f, 0f), new Vector3(0f, 90f, 0f));
                count += AddExteriorProp(visualRoot, SpaceBaseModule01C, "BH9_Luminastem_Module_East", 2.6f, new Vector3(4.2f, 0f, 0f), new Vector3(0f, -90f, 0f));
            }

            return count;
        }

        private static int AddExteriorProp(Transform parent, string path, string name, float targetLargestAxis, Vector3 localPosition, Vector3 localEuler)
        {
            var prefab = LoadPrefab(path);
            var prop = InstantiatePrefab(prefab, parent, name);
            if (prop == null)
            {
                return 0;
            }

            RemoveRuntimeConflicts(prop);
            FitToBounds(prop.transform, targetLargestAxis, localPosition);
            prop.transform.localRotation = Quaternion.Euler(localEuler);
            return 1;
        }

        private static int AddInteriorKitProp(Transform parent, string path, string name, float targetLargestAxis, Vector3 localPosition, Vector3 localEuler, int rendererBudget)
        {
            var prefab = LoadPrefab(path);
            var prop = InstantiatePrefab(prefab, parent, name);
            if (prop == null)
            {
                return 0;
            }

            RemoveRuntimeConflicts(prop);
            FitToBounds(prop.transform, targetLargestAxis, localPosition);
            prop.transform.localRotation = Quaternion.Euler(localEuler);
            LimitRendererComplexity(prop, Mathf.Max(4, rendererBudget));
            return 1;
        }

        private static string ResolveInteriorMaterialSource(FleetNode node, int index, InteriorSurfaceRole role)
        {
            var nodeId = (node?.id ?? string.Empty).ToLowerInvariant();
            if (role == InteriorSurfaceRole.Trim)
            {
                if (nodeId.Contains("lore"))
                {
                    return PanelFull;
                }

                if (nodeId.Contains("avatar"))
                {
                    return PanelRectangularScreen03;
                }

                if (nodeId.Contains("overwatch") || nodeId.Contains("open-tasks"))
                {
                    return HoloScreen;
                }

                if (nodeId.Contains("janus") || nodeId.Contains("aholo"))
                {
                    return HoloWindow;
                }

                return ConsoleGroup;
            }

            if (role == InteriorSurfaceRole.Floor)
            {
                if (nodeId.Contains("lore"))
                {
                    return InteriorGrid01;
                }

                if (nodeId.Contains("avatar"))
                {
                    return InteriorGrid01;
                }

                return index % 2 == 0 ? InteriorModule02 : Corridor;
            }

            if (nodeId.Contains("lore"))
            {
                return index % 2 == 0 ? InteriorWallComputer01 : InteriorWallPipes01;
            }

            if (nodeId.Contains("avatar"))
            {
                return index % 2 == 0 ? InteriorWallComputer01 : InteriorWallPipes02;
            }

            if (nodeId.Contains("luminastem"))
            {
                return StationRoom;
            }

            if (nodeId.Contains("janus") || nodeId.Contains("overwatch"))
            {
                return CommandCenter;
            }

            if (nodeId.Contains("open-tasks"))
            {
                return InteriorModule03;
            }

            return index % 3 == 0 ? InfinityInterior : InteriorRoom;
        }

        private static string ResolveInteriorMaterialAsset(FleetNode node, int index, InteriorSurfaceRole role)
        {
            var nodeId = (node?.id ?? string.Empty).ToLowerInvariant();
            if (role == InteriorSurfaceRole.Floor)
            {
                return KitMaterialFloor;
            }

            if (role == InteriorSurfaceRole.Trim)
            {
                if (nodeId.Contains("lore"))
                {
                    return index % 2 == 0 ? KitMaterialTargetYellow : KitMaterialRectangularScreenC;
                }

                if (nodeId.Contains("avatar"))
                {
                    return index % 2 == 0 ? KitMaterialRectangularScreenA : KitMaterialCircularScreenB;
                }

                if (nodeId.Contains("janus") || nodeId.Contains("aholo"))
                {
                    return index % 2 == 0 ? KitMaterialStargateWarp : KitMaterialForceField01;
                }

                if (nodeId.Contains("overwatch"))
                {
                    return index % 2 == 0 ? KitMaterialTargetBlue : KitMaterialRectangularScreenB;
                }

                if (nodeId.Contains("open-tasks"))
                {
                    return index % 2 == 0 ? KitMaterialTargetOrange : KitMaterialComputer03;
                }

                return KitMaterialRectangularScreenB;
            }

            if (nodeId.Contains("lore"))
            {
                return index % 2 == 0 ? KitMaterialWall13 : KitMaterialWall13Green;
            }

            if (nodeId.Contains("avatar"))
            {
                return index % 2 == 0 ? KitMaterialWall03Blue : KitMaterialWall13Red;
            }

            if (nodeId.Contains("janus") || nodeId.Contains("aholo"))
            {
                return index % 2 == 0 ? KitMaterialWall20Decals : KitMaterialWall20;
            }

            if (nodeId.Contains("overwatch"))
            {
                return index % 2 == 0 ? KitMaterialWall07HalfLight : KitMaterialWall07;
            }

            if (nodeId.Contains("open-tasks"))
            {
                return index % 2 == 0 ? KitMaterialWall03Green : KitMaterialWall18;
            }

            if (nodeId.Contains("luminastem"))
            {
                return KitMaterialWall13Green;
            }

            return index % 2 == 0 ? KitMaterialWall03 : KitMaterialWall18;
        }

        private static Material CreateInteriorKitMaterial(
            string materialName,
            string sourcePrefabPath,
            Color fallbackBase,
            Color fallbackEmission,
            Color accentColor,
            float tintStrength,
            string sourceMaterialPath = null)
        {
            var sourceMaterial = FindKitMaterialAsset(sourceMaterialPath) ?? FindKitMaterial(sourcePrefabPath);
            if (sourceMaterial == null)
            {
                return CreateMaterial(materialName, fallbackBase, fallbackEmission);
            }

            var material = new Material(sourceMaterial)
            {
                name = "BH Runtime Kit " + materialName
            };
            TintMaterial(material, accentColor, Mathf.Clamp01(tintStrength), fallbackEmission);
            return material;
        }

        private static Material FindKitMaterialAsset(string sourceMaterialPath)
        {
            if (string.IsNullOrWhiteSpace(sourceMaterialPath))
            {
                return null;
            }

            var runtimeMaterial = HapaShipKitRuntimeLibrary.LoadMaterial(sourceMaterialPath);
            if (runtimeMaterial != null)
            {
                return runtimeMaterial;
            }

#if UNITY_EDITOR
            return AssetDatabase.LoadAssetAtPath<Material>(sourceMaterialPath);
#else
            return null;
#endif
        }

        private static Material FindKitMaterial(string sourcePrefabPath)
        {
            var prefab = LoadPrefab(sourcePrefabPath);
            if (prefab == null)
            {
                return null;
            }

            var renderers = prefab.GetComponentsInChildren<Renderer>(true);
            Material fallback = null;
            Material texturedFallback = null;
            Material emissiveFallback = null;
            for (var i = 0; i < renderers.Length; i++)
            {
                var renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }

                var materials = renderer.sharedMaterials;
                for (var materialIndex = 0; materialIndex < materials.Length; materialIndex++)
                {
                    var material = materials[materialIndex];
                    if (material == null)
                    {
                        continue;
                    }

                    fallback ??= material;
                    if (MaterialHasTexture(material) && !MaterialHasEmission(material))
                    {
                        return material;
                    }

                    if (MaterialHasTexture(material))
                    {
                        texturedFallback ??= material;
                    }

                    if (MaterialHasEmission(material))
                    {
                        emissiveFallback ??= material;
                    }
                }
            }

            return texturedFallback ?? emissiveFallback ?? fallback;
        }

        private static bool MaterialHasTexture(Material material)
        {
            if (material == null)
            {
                return false;
            }

            return (material.HasProperty("_BaseMap") && material.GetTexture("_BaseMap") != null) ||
                   (material.HasProperty("_MainTex") && material.GetTexture("_MainTex") != null) ||
                   (material.HasProperty("_BaseColorMap") && material.GetTexture("_BaseColorMap") != null);
        }

        private static bool MaterialHasEmission(Material material)
        {
            return material != null &&
                   material.HasProperty("_EmissionColor") &&
                   material.GetColor("_EmissionColor").maxColorComponent > 0.02f;
        }

        private static void TintMaterial(Material material, Color accentColor, float tintStrength, Color fallbackEmission)
        {
            if (material == null)
            {
                return;
            }

            var preserveTransparency = IsTransparentKitMaterial(material);
            var tint = Color.Lerp(Color.white, accentColor, tintStrength);
            if (material.HasProperty("_BaseColor"))
            {
                var color = material.GetColor("_BaseColor") * tint * 0.78f;
                color.a = preserveTransparency ? Mathf.Clamp(color.a, 0.34f, 0.72f) : 1f;
                material.SetColor("_BaseColor", color);
            }
            else if (material.HasProperty("_Color"))
            {
                var color = material.GetColor("_Color") * tint * 0.78f;
                color.a = preserveTransparency ? Mathf.Clamp(color.a, 0.34f, 0.72f) : 1f;
                material.SetColor("_Color", color);
            }

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                var currentEmission = material.GetColor("_EmissionColor");
                var emission = currentEmission.maxColorComponent > 0.02f
                    ? Color.Lerp(currentEmission * 0.28f, accentColor * 0.55f, tintStrength * 0.45f)
                    : fallbackEmission;
                material.SetColor("_EmissionColor", emission);
            }

            if (preserveTransparency)
            {
                if (material.HasProperty("_Surface"))
                {
                    material.SetFloat("_Surface", 1f);
                }

                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.EnableKeyword("_ALPHABLEND_ON");
                material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                return;
            }

            if (material.HasProperty("_Surface"))
            {
                material.SetFloat("_Surface", 0f);
            }

            material.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.DisableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = -1;
        }

        private static bool IsTransparentKitMaterial(Material material)
        {
            if (material == null)
            {
                return false;
            }

            var materialName = material.name ?? string.Empty;
            return material.renderQueue >= (int)UnityEngine.Rendering.RenderQueue.Transparent ||
                   materialName.IndexOf("Glass", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   materialName.IndexOf("ForceField", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   materialName.IndexOf("HUD", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   materialName.IndexOf("Stargate_Warp", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static void CreateJanusGatewayCrown(Transform parent)
        {
            var root = new GameObject("BH9_Janus_GatewayCrown").transform;
            root.SetParent(parent, false);

            var cyan = new Color(0.28f, 1f, 1f);
            var gold = new Color(1f, 0.76f, 0.34f);
            var crownMaterial = CreateMaterial("Janus Gateway Crown", cyan * 0.62f, cyan * 1.8f);
            var warmMaterial = CreateMaterial("Janus Gateway Warm Spine", gold * 0.45f, gold * 1.25f);

            CreateGatewayRing(root, "BH9_Janus_GatewayOuterRing", new Vector3(0f, 1.42f, -3.42f), 2.95f, 128, 0.075f, crownMaterial);
            CreateGatewayRing(root, "BH9_Janus_GatewayInnerRing", new Vector3(0f, 1.42f, -3.42f), 2.22f, 96, 0.045f, warmMaterial);
            CreateGatewaySpine(root, "BH9_Janus_GatewayVerticalSpine", new Vector3(0f, 1.42f, -3.44f), new Vector3(0.08f, 6.1f, 0.08f), crownMaterial);
            CreateGatewaySpine(root, "BH9_Janus_GatewayRunwayBeam", new Vector3(0f, -0.52f, -1.05f), new Vector3(0.18f, 0.08f, 4.9f), crownMaterial);
        }

        private static void CreateGatewayRing(Transform parent, string name, Vector3 localCenter, float radius, int segments, float width, Material material)
        {
            var ringObject = new GameObject(name);
            ringObject.transform.SetParent(parent, false);
            ringObject.transform.localPosition = localCenter;
            var ring = ringObject.AddComponent<LineRenderer>();
            ring.useWorldSpace = false;
            ring.loop = true;
            ring.positionCount = Mathf.Max(24, segments);
            ring.widthMultiplier = width;
            ring.sharedMaterial = material;
            for (var i = 0; i < ring.positionCount; i++)
            {
                var angle = Mathf.PI * 2f * i / ring.positionCount;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f));
            }
        }

        private static void CreateGatewaySpine(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Material material)
        {
            var spine = GameObject.CreatePrimitive(PrimitiveType.Cube);
            spine.name = name;
            spine.transform.SetParent(parent, false);
            spine.transform.localPosition = localPosition;
            spine.transform.localScale = localScale;
            AssignMaterial(spine, material);
            DisableCollider(spine);
        }

        private static void CreateOverwatchCommandArkBeacon(Transform parent)
        {
            var root = new GameObject("BH9_Overwatch_CommandArkBeacon").transform;
            root.SetParent(parent, false);
            root.localPosition = new Vector3(0f, 2.45f, 3.18f);
            root.localRotation = Quaternion.Euler(8f, 180f, 0f);

            var cyan = new Color(0.24f, 0.95f, 1f);
            var green = new Color(0.42f, 1f, 0.58f);
            var gold = new Color(1f, 0.76f, 0.34f);
            var violet = new Color(0.72f, 0.62f, 1f);
            var backplate = CreateMaterial("Overwatch Exterior Board Backplate", new Color(0.012f, 0.022f, 0.034f), cyan * 0.34f);
            var frame = CreateMaterial("Overwatch Exterior Board Frame", new Color(0.04f, 0.14f, 0.16f), cyan * 1.35f);
            var active = CreateMaterial("Overwatch Exterior Active Lane", gold * 0.42f, gold * 1.65f);
            var mast = CreateMaterial("Overwatch Exterior Signal Mast", cyan * 0.65f, cyan * 1.75f);

            CreateShellPart(root, "BH9_Overwatch_BoardBackplate", Vector3.zero, new Vector3(4.55f, 2.05f, 0.08f), backplate);
            CreateShellPart(root, "BH9_Overwatch_BoardHeader", new Vector3(0f, 0.82f, -0.055f), new Vector3(4.25f, 0.24f, 0.055f), frame);
            CreateShellPart(root, "BH9_Overwatch_BoardFooterPulse", new Vector3(0f, -0.88f, -0.058f), new Vector3(4.1f, 0.07f, 0.05f), frame);
            CreateShellPart(root, "BH9_Overwatch_RadarMastCenter", new Vector3(0f, 1.35f, -0.015f), new Vector3(0.055f, 0.92f, 0.055f), mast);
            CreateShellPart(root, "BH9_Overwatch_RadarMastLeft", new Vector3(-1.86f, 1.18f, -0.015f), new Vector3(0.045f, 0.55f, 0.045f), mast);
            CreateShellPart(root, "BH9_Overwatch_RadarMastRight", new Vector3(1.86f, 1.18f, -0.015f), new Vector3(0.045f, 0.55f, 0.045f), mast);
            CreateGatewayRing(root, "BH9_Overwatch_RadarSweepOuter", new Vector3(0f, 1.83f, -0.058f), 0.48f, 96, 0.028f, mast);
            CreateGatewayRing(root, "BH9_Overwatch_RadarSweepInner", new Vector3(0f, 1.83f, -0.058f), 0.25f, 72, 0.018f, frame);

            CreateExteriorBoardText(root, "BH9_Overwatch_Title", "OVERWATCH ARK", new Vector3(0f, 0.84f, -0.105f), 0.038f, 56, Color.Lerp(Color.white, cyan, 0.25f));
            CreateExteriorBoardText(root, "BH9_Overwatch_Subtitle", "BH9 BOARD", new Vector3(0f, 0.62f, -0.105f), 0.021f, 32, green);
            CreateExteriorBoardText(root, "BH9_Overwatch_ActiveCard", "ACTIVE CARD 1", new Vector3(0f, -0.76f, -0.105f), 0.03f, 44, gold);

            CreateOverwatchBoardLane(root, "BACKLOG", "47", new Vector3(1.5f, -0.13f, -0.065f), cyan, 0.78f);
            CreateOverwatchBoardLane(root, "READY", "1", new Vector3(0.5f, -0.13f, -0.065f), green, 0.32f);
            CreateOverwatchBoardLane(root, "ACTIVE", "1", new Vector3(-0.5f, -0.13f, -0.072f), gold, 0.52f);
            CreateOverwatchBoardLane(root, "DONE", "16", new Vector3(-1.5f, -0.13f, -0.065f), violet, 0.68f);
            CreateShellPart(root, "BH9_Overwatch_ActiveLaneHalo", new Vector3(-0.5f, -0.13f, -0.095f), new Vector3(0.86f, 1.14f, 0.024f), active);
        }

        private static void CreateOverwatchBoardLane(Transform parent, string label, string count, Vector3 localPosition, Color color, float fill)
        {
            var root = new GameObject("BH9_Overwatch_Lane_" + SanitizeName(label)).transform;
            root.SetParent(parent, false);
            root.localPosition = localPosition;

            var backplate = CreateMaterial("Overwatch Lane " + label + " Backplate", Color.Lerp(new Color(0.015f, 0.024f, 0.035f), color, 0.12f), color * 0.24f);
            var lane = CreateMaterial("Overwatch Lane " + label, color * 0.52f, color * 1.25f);
            CreateShellPart(root, "BH9_Overwatch_Lane_Backplate", Vector3.zero, new Vector3(0.78f, 1.08f, 0.045f), backplate);
            CreateShellPart(root, "BH9_Overwatch_Lane_Header", new Vector3(0f, 0.43f, -0.035f), new Vector3(0.68f, 0.075f, 0.035f), lane);
            CreateShellPart(root, "BH9_Overwatch_Lane_Fill", new Vector3(0f, -0.38f + Mathf.Clamp01(fill) * 0.32f, -0.038f), new Vector3(0.58f, Mathf.Lerp(0.12f, 0.72f, Mathf.Clamp01(fill)), 0.035f), lane);
            CreateShellPart(root, "BH9_Overwatch_Lane_TickA", new Vector3(-0.18f, -0.18f, -0.045f), new Vector3(0.09f, 0.08f, 0.03f), lane);
            CreateShellPart(root, "BH9_Overwatch_Lane_TickB", new Vector3(0.18f, 0.06f, -0.045f), new Vector3(0.09f, 0.08f, 0.03f), lane);

            CreateExteriorBoardText(root, "BH9_Overwatch_LaneLabel", label, new Vector3(0f, 0.43f, -0.082f), 0.0145f, 24, Color.Lerp(Color.white, color, 0.2f));
            CreateExteriorBoardText(root, "BH9_Overwatch_LaneCount", count, new Vector3(0f, 0.09f, -0.082f), 0.046f, 64, color);
        }

        private static void CreateExteriorBoardText(Transform parent, string name, string value, Vector3 localPosition, float characterSize, int fontSize, Color color)
        {
            var label = new GameObject(name);
            label.transform.SetParent(parent, false);
            label.transform.localPosition = localPosition;
            label.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var text = label.AddComponent<TextMesh>();
            text.text = value;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = fontSize;
            text.characterSize = characterSize;
            text.color = color;
        }

        private static void CreateQuestRelayTenderRig(Transform parent)
        {
            var root = new GameObject("BH9_Quest_RelayTenderRig").transform;
            root.SetParent(parent, false);

            var amber = new Color(1f, 0.72f, 0.28f);
            var cyan = new Color(0.24f, 0.95f, 1f);
            var green = new Color(0.42f, 1f, 0.58f);
            var hull = CreateMaterial("Quest Relay Tender Hull", new Color(0.05f, 0.055f, 0.055f), amber * 0.34f);
            var signal = CreateMaterial("Quest Relay Signal", cyan * 0.6f, cyan * 1.6f);
            var ready = CreateMaterial("Quest Relay Ready Capsule", green * 0.52f, green * 1.25f);
            var blocked = CreateMaterial("Quest Relay Blocker Capsule", amber * 0.58f, amber * 1.35f);

            CreateShellPart(root, "BH9_Quest_RelayBoom_Left", new Vector3(-2.9f, 0.78f, 0.2f), new Vector3(2.4f, 0.08f, 0.08f), signal);
            CreateShellPart(root, "BH9_Quest_RelayBoom_Right", new Vector3(2.9f, 0.78f, 0.2f), new Vector3(2.4f, 0.08f, 0.08f), signal);
            CreateShellPart(root, "BH9_Quest_RelayBoom_Spine", new Vector3(0f, 0.78f, 0.2f), new Vector3(0.1f, 0.1f, 4.1f), signal);
            CreateShellPart(root, "BH9_Quest_DispatchMast", new Vector3(0f, 2.08f, 1.55f), new Vector3(0.08f, 1.85f, 0.08f), signal);
            CreateGatewayRing(root, "BH9_Quest_DispatchBeacon", new Vector3(0f, 3.1f, 1.55f), 0.46f, 88, 0.026f, signal);

            CreateShellPart(root, "BH9_Quest_Capsule_Ready", new Vector3(-0.86f, 0.58f, 2.95f), new Vector3(0.46f, 0.26f, 0.82f), ready);
            CreateShellPart(root, "BH9_Quest_Capsule_Active", new Vector3(0f, 0.58f, 3.04f), new Vector3(0.46f, 0.26f, 0.82f), signal);
            CreateShellPart(root, "BH9_Quest_Capsule_Blocked", new Vector3(0.86f, 0.58f, 2.95f), new Vector3(0.46f, 0.26f, 0.82f), blocked);
            CreateShellPart(root, "BH9_Quest_CapsuleRail", new Vector3(0f, 0.36f, 2.95f), new Vector3(2.25f, 0.06f, 0.08f), hull);

            var panel = new GameObject("BH9_Quest_RelayBeaconPanel").transform;
            panel.SetParent(root, false);
            panel.localPosition = new Vector3(0f, 1.58f, 3.05f);
            panel.localRotation = Quaternion.Euler(8f, 180f, 0f);
            CreateShellPart(panel, "BH9_Quest_RelayBeacon_Backplate", Vector3.zero, new Vector3(3.25f, 1.14f, 0.07f), hull);
            CreateShellPart(panel, "BH9_Quest_RelayBeacon_Header", new Vector3(0f, 0.42f, -0.05f), new Vector3(3.02f, 0.13f, 0.05f), signal);
            CreateExteriorBoardText(panel, "BH9_Quest_RelayBeacon_Title", "QUEST RELAY", new Vector3(0f, 0.42f, -0.095f), 0.035f, 52, Color.Lerp(Color.white, amber, 0.25f));
            CreateExteriorBoardText(panel, "BH9_Quest_RelayBeacon_Subtitle", "OPEN TASKS TENDER", new Vector3(0f, 0.12f, -0.095f), 0.023f, 34, cyan);
            CreateExteriorBoardText(panel, "BH9_Quest_RelayBeacon_Status", "READY / BLOCKED / HANDOFF", new Vector3(0f, -0.22f, -0.095f), 0.02f, 30, green);
        }

        private static void CreateLoreArchiveArk(Transform parent)
        {
            var root = new GameObject("BH9_Lore_ArchiveArk").transform;
            root.SetParent(parent, false);

            var gold = new Color(1f, 0.72f, 0.3f);
            var violet = new Color(0.72f, 0.62f, 1f);
            var ivory = new Color(1f, 0.92f, 0.72f);
            var cyan = new Color(0.24f, 0.95f, 1f);
            var stackMaterial = CreateMaterial("Lore Archive Warm Stacks", new Color(0.18f, 0.13f, 0.055f), gold * 0.72f);
            var violetMaterial = CreateMaterial("Lore Archive Violet Provenance", new Color(0.065f, 0.045f, 0.12f), violet * 0.86f);
            var ivoryMaterial = CreateMaterial("Lore Archive Ivory Index", new Color(0.26f, 0.22f, 0.16f), ivory * 0.58f);
            var cyanMaterial = CreateMaterial("Lore Archive Source Cyan", new Color(0.035f, 0.095f, 0.105f), cyan * 0.85f);

            CreateGatewayRing(root, "BH9_Lore_LibraryRing_Outer", new Vector3(0f, 1.44f, -3.14f), 2.48f, 128, 0.064f, stackMaterial);
            CreateGatewayRing(root, "BH9_Lore_LibraryRing_Middle", new Vector3(0f, 1.44f, -3.16f), 1.92f, 112, 0.04f, violetMaterial);
            CreateGatewayRing(root, "BH9_Lore_LibraryRing_Inner", new Vector3(0f, 1.44f, -3.18f), 1.38f, 96, 0.026f, cyanMaterial);

            CreateShellPart(root, "BH9_Lore_ArchiveSpine_Back", new Vector3(0f, 1.44f, -3.22f), new Vector3(0.14f, 4.15f, 0.09f), ivoryMaterial);
            CreateShellPart(root, "BH9_Lore_ArchiveSpine_Runway", new Vector3(0f, 0.28f, -1.58f), new Vector3(0.13f, 0.09f, 3.45f), stackMaterial);

            for (var i = 0; i < 5; i++)
            {
                var y = 0.48f + i * 0.38f;
                var width = 0.9f + (i % 2) * 0.22f;
                CreateShellPart(root, "BH9_Lore_PortStack_" + i.ToString("00"), new Vector3(-2.35f, y, -1.52f), new Vector3(width, 0.11f, 0.16f), i % 2 == 0 ? stackMaterial : ivoryMaterial);
                CreateShellPart(root, "BH9_Lore_StarboardStack_" + i.ToString("00"), new Vector3(2.35f, y, -1.52f), new Vector3(width, 0.11f, 0.16f), i % 2 == 0 ? ivoryMaterial : stackMaterial);
            }

            for (var i = 0; i < 4; i++)
            {
                var x = -1.35f + i * 0.9f;
                CreateShellPart(root, "BH9_Lore_SourceTile_" + i.ToString("00"), new Vector3(x, 0.82f, 2.36f), new Vector3(0.54f, 0.62f, 0.055f), i % 2 == 0 ? violetMaterial : cyanMaterial);
            }

            var panel = new GameObject("BH9_Lore_ArchiveIdentityPanel").transform;
            panel.SetParent(root, false);
            panel.localPosition = new Vector3(0f, 1.52f, 2.82f);
            panel.localRotation = Quaternion.Euler(5f, 180f, 0f);
            CreateShellPart(panel, "BH9_Lore_ArchivePanel_Backplate", Vector3.zero, new Vector3(3.7f, 1.18f, 0.07f), CreateMaterial("Lore Archive Panel Backplate", new Color(0.025f, 0.022f, 0.035f), violet * 0.32f));
            CreateShellPart(panel, "BH9_Lore_ArchivePanel_Header", new Vector3(0f, 0.43f, -0.052f), new Vector3(3.42f, 0.14f, 0.05f), stackMaterial);
            CreateShellPart(panel, "BH9_Lore_ArchivePanel_SourceLine", new Vector3(0f, -0.37f, -0.052f), new Vector3(3.1f, 0.06f, 0.05f), cyanMaterial);
            CreateExteriorBoardText(panel, "BH9_Lore_ArchivePanel_Title", "LORE ARCHIVE", new Vector3(0f, 0.43f, -0.095f), 0.037f, 54, Color.Lerp(Color.white, gold, 0.18f));
            CreateExteriorBoardText(panel, "BH9_Lore_ArchivePanel_Subtitle", "CANON / INFERENCE / SOURCES", new Vector3(0f, 0.1f, -0.095f), 0.023f, 34, ivory);
            CreateExteriorBoardText(panel, "BH9_Lore_ArchivePanel_Status", "PROVENANCE FIRST", new Vector3(0f, -0.22f, -0.095f), 0.021f, 32, violet);
        }

        private static void CreateAvatarFoundryExteriorRig(Transform parent)
        {
            var root = new GameObject("BH9_Avatar_FoundryRig").transform;
            root.SetParent(parent, false);

            var rose = new Color(1f, 0.48f, 0.82f);
            var cyan = new Color(0.22f, 0.98f, 1f);
            var violet = new Color(0.74f, 0.62f, 1f);
            var steel = new Color(0.09f, 0.105f, 0.13f);
            var bay = CreateMaterial("Avatar Foundry Bay Steel", steel, cyan * 0.32f);
            var roseGlow = CreateMaterial("Avatar Foundry Rose Identity", rose * 0.48f, rose * 1.55f);
            var cyanGlow = CreateMaterial("Avatar Foundry Cyan Rig", cyan * 0.52f, cyan * 1.55f);
            var violetGlow = CreateMaterial("Avatar Foundry Violet Crew", violet * 0.5f, violet * 1.25f);
            var glass = CreateMaterial("Avatar Foundry Silhouette Glass", new Color(0.035f, 0.11f, 0.13f), cyan * 1.1f);

            CreateShellPart(root, "BH9_Avatar_RigBay_Backbone", new Vector3(0f, 1.12f, 0f), new Vector3(0.16f, 0.16f, 5.55f), bay);
            CreateShellPart(root, "BH9_Avatar_RigBay_LeftRail", new Vector3(-2.55f, 1.38f, 0.2f), new Vector3(0.12f, 0.12f, 4.85f), cyanGlow);
            CreateShellPart(root, "BH9_Avatar_RigBay_RightRail", new Vector3(2.55f, 1.38f, 0.2f), new Vector3(0.12f, 0.12f, 4.85f), cyanGlow);
            CreateShellPart(root, "BH9_Avatar_RigBay_Crossbeam", new Vector3(0f, 2.48f, 0.2f), new Vector3(5.34f, 0.1f, 0.12f), roseGlow);
            CreateShellPart(root, "BH9_Avatar_RigBay_LiftTrolley", new Vector3(0f, 2.2f, 1.32f), new Vector3(0.78f, 0.32f, 0.18f), violetGlow);
            CreateShellPart(root, "BH9_Avatar_RigBay_LiftLine", new Vector3(0f, 1.62f, 1.32f), new Vector3(0.055f, 1.08f, 0.055f), cyanGlow);

            CreateShellPart(root, "BH9_Avatar_SilhouetteGlass", new Vector3(0f, 1.76f, 2.92f), new Vector3(1.34f, 1.78f, 0.045f), glass);
            CreateGatewayRing(root, "BH9_Avatar_PortraitRing_Outer", new Vector3(0f, 1.76f, 2.98f), 1.28f, 128, 0.052f, roseGlow);
            CreateGatewayRing(root, "BH9_Avatar_PortraitRing_Inner", new Vector3(0f, 1.76f, 3.0f), 0.82f, 96, 0.032f, cyanGlow);
            CreateAvatarSilhouette(root, new Vector3(0f, 1.76f, 2.94f), roseGlow, cyanGlow);

            CreateShellPart(root, "BH9_Avatar_PodDock_Left", new Vector3(-1.28f, 0.54f, 2.66f), new Vector3(0.82f, 0.08f, 0.36f), bay);
            CreateShellPart(root, "BH9_Avatar_PodDock_Center", new Vector3(0f, 0.54f, 2.82f), new Vector3(0.96f, 0.08f, 0.44f), bay);
            CreateShellPart(root, "BH9_Avatar_PodDock_Right", new Vector3(1.28f, 0.54f, 2.66f), new Vector3(0.82f, 0.08f, 0.36f), bay);

            var panel = new GameObject("BH9_Avatar_ExteriorIdentityPanel").transform;
            panel.SetParent(root, false);
            panel.localPosition = new Vector3(0f, 1.34f, 3.44f);
            panel.localRotation = Quaternion.Euler(6f, 180f, 0f);
            CreateShellPart(panel, "BH9_Avatar_IdentityPanel_Backplate", Vector3.zero, new Vector3(3.55f, 1.06f, 0.07f), bay);
            CreateShellPart(panel, "BH9_Avatar_IdentityPanel_Header", new Vector3(0f, 0.39f, -0.052f), new Vector3(3.24f, 0.13f, 0.05f), roseGlow);
            CreateShellPart(panel, "BH9_Avatar_IdentityPanel_RigLine", new Vector3(0f, -0.35f, -0.052f), new Vector3(2.92f, 0.055f, 0.05f), cyanGlow);
            CreateExteriorBoardText(panel, "BH9_Avatar_IdentityPanel_Title", "AVATAR FOUNDRY", new Vector3(0f, 0.39f, -0.095f), 0.035f, 52, Color.Lerp(Color.white, rose, 0.18f));
            CreateExteriorBoardText(panel, "BH9_Avatar_IdentityPanel_Subtitle", "IDENTITY / RIG / CREW", new Vector3(0f, 0.08f, -0.095f), 0.022f, 32, cyan);
            CreateExteriorBoardText(panel, "BH9_Avatar_IdentityPanel_Status", "EMBODIMENT BAY LIVE", new Vector3(0f, -0.22f, -0.095f), 0.02f, 30, violet);

            for (var i = 0; i < 4; i++)
            {
                var x = -1.14f + i * 0.76f;
                var material = i % 2 == 0 ? roseGlow : cyanGlow;
                CreateShellPart(root, "BH9_Avatar_CrewRoleChip_" + i.ToString("00"), new Vector3(x, 0.86f, 3.18f), new Vector3(0.42f, 0.17f, 0.05f), material);
            }

            CreateAvatarExteriorLight(root, "BH9_Avatar_Rose_KeyLight", new Vector3(-1.55f, 2.8f, 2.15f), rose, 2.1f, 6.4f);
            CreateAvatarExteriorLight(root, "BH9_Avatar_Cyan_RimLight", new Vector3(1.72f, 2.45f, -1.4f), cyan, 1.6f, 5.8f);
            CreateAvatarExteriorLight(root, "BH9_Avatar_Violet_PodGlow", new Vector3(0f, 1.3f, 2.3f), violet, 1.25f, 4.6f);
        }

        private static void CreateAholoObservatoryRig(Transform parent)
        {
            var root = new GameObject("BH9_Aholo_ObservatoryRig").transform;
            root.SetParent(parent, false);

            var cyan = new Color(0.22f, 0.98f, 1f);
            var magenta = new Color(1f, 0.46f, 0.86f);
            var green = new Color(0.48f, 1f, 0.68f);
            var amber = new Color(1f, 0.72f, 0.28f);
            var hull = CreateMaterial("Aholo Observatory Hull", new Color(0.025f, 0.04f, 0.052f), cyan * 0.36f);
            var cyanGlow = CreateMaterial("Aholo Source Safe Cyan", cyan * 0.52f, cyan * 1.55f);
            var magentaGlow = CreateMaterial("Aholo Splat Magenta", magenta * 0.52f, magenta * 1.45f);
            var greenGlow = CreateMaterial("Aholo Manifest Green", green * 0.5f, green * 1.35f);
            var amberGlow = CreateMaterial("Aholo Session Amber", amber * 0.52f, amber * 1.28f);
            var glass = CreateMaterial("Aholo Projection Glass", new Color(0.03f, 0.12f, 0.13f), cyan * 1.12f);

            CreateShellPart(root, "BH9_Aholo_ObservatorySpine", new Vector3(0f, 1.28f, 0.15f), new Vector3(0.16f, 0.14f, 5.65f), hull);
            CreateShellPart(root, "BH9_Aholo_PortArrayRail", new Vector3(-2.42f, 1.16f, 0.15f), new Vector3(0.12f, 0.12f, 4.35f), cyanGlow);
            CreateShellPart(root, "BH9_Aholo_StarboardArrayRail", new Vector3(2.42f, 1.16f, 0.15f), new Vector3(0.12f, 0.12f, 4.35f), cyanGlow);
            CreateShellPart(root, "BH9_Aholo_ProjectionBoom", new Vector3(0f, 1.72f, 2.78f), new Vector3(3.9f, 0.11f, 0.13f), magentaGlow);
            CreateShellPart(root, "BH9_Aholo_SourceSafeRunway", new Vector3(0f, 0.42f, 1.16f), new Vector3(0.22f, 0.08f, 3.4f), greenGlow);
            CreateShellPart(root, "BH9_Aholo_ViewerGlassPlane", new Vector3(0f, 1.7f, 3.08f), new Vector3(2.1f, 1.46f, 0.042f), glass);

            CreateGatewayRing(root, "BH9_Aholo_SplatProjection_Outer", new Vector3(0f, 1.72f, 3.12f), 1.42f, 128, 0.054f, cyanGlow);
            CreateGatewayRing(root, "BH9_Aholo_SplatProjection_Middle", new Vector3(0f, 1.72f, 3.14f), 1.04f, 96, 0.034f, magentaGlow);
            CreateGatewayRing(root, "BH9_Aholo_SplatProjection_Inner", new Vector3(0f, 1.72f, 3.16f), 0.62f, 72, 0.022f, greenGlow);

            CreateAholoSplatCloud(root, new Vector3(0f, 1.72f, 3.02f), cyanGlow, magentaGlow, greenGlow);
            CreateAholoManifestRail(root, greenGlow, amberGlow, cyanGlow);
            CreateAholoViewerPanel(root, hull, cyanGlow, greenGlow, amberGlow, cyan, green, amber);

            CreateExteriorPointLight(root, "BH9_Aholo_Cyan_ProjectorLight", new Vector3(0f, 2.2f, 2.55f), cyan, 1.55f, 5.8f);
            CreateExteriorPointLight(root, "BH9_Aholo_Magenta_RimLight", new Vector3(-1.8f, 2.35f, 0.35f), magenta, 1.05f, 4.9f);
        }

        private static void CreateAholoSplatCloud(Transform parent, Vector3 localCenter, Material cyanMaterial, Material magentaMaterial, Material greenMaterial)
        {
            var offsets = new[]
            {
                new Vector3(-0.58f, 0.42f, -0.08f),
                new Vector3(-0.18f, 0.52f, -0.02f),
                new Vector3(0.28f, 0.4f, -0.06f),
                new Vector3(0.62f, 0.16f, 0.02f),
                new Vector3(-0.72f, -0.04f, 0.03f),
                new Vector3(-0.28f, 0.02f, -0.04f),
                new Vector3(0.18f, 0.08f, 0.05f),
                new Vector3(0.54f, -0.18f, -0.02f),
                new Vector3(-0.48f, -0.46f, 0.04f),
                new Vector3(-0.02f, -0.38f, -0.03f),
                new Vector3(0.42f, -0.48f, 0.02f),
                new Vector3(0.02f, 0.72f, 0.01f)
            };

            for (var i = 0; i < offsets.Length; i++)
            {
                var point = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                point.name = "BH9_Aholo_SplatPoint_" + i.ToString("00");
                point.transform.SetParent(parent, false);
                point.transform.localPosition = localCenter + offsets[i];
                var scale = i % 3 == 0 ? 0.11f : 0.08f;
                point.transform.localScale = new Vector3(scale, scale, scale);
                AssignMaterial(point, i % 3 == 0 ? magentaMaterial : i % 3 == 1 ? cyanMaterial : greenMaterial);
                DisableCollider(point);
            }
        }

        private static void CreateAholoManifestRail(Transform parent, Material greenMaterial, Material amberMaterial, Material cyanMaterial)
        {
            for (var i = 0; i < 5; i++)
            {
                var z = -1.92f + i * 0.66f;
                var material = i % 2 == 0 ? greenMaterial : amberMaterial;
                CreateShellPart(parent, "BH9_Aholo_ManifestShard_" + i.ToString("00"), new Vector3(-1.9f, 0.78f + i * 0.08f, z), new Vector3(0.6f, 0.14f, 0.06f), material);
                CreateShellPart(parent, "BH9_Aholo_SessionShard_" + i.ToString("00"), new Vector3(1.9f, 0.78f + i * 0.08f, z), new Vector3(0.6f, 0.14f, 0.06f), i % 2 == 0 ? cyanMaterial : material);
            }
        }

        private static void CreateAholoViewerPanel(
            Transform parent,
            Material hullMaterial,
            Material cyanMaterial,
            Material greenMaterial,
            Material amberMaterial,
            Color cyan,
            Color green,
            Color amber)
        {
            var panel = new GameObject("BH9_Aholo_ViewerSessionPanel").transform;
            panel.SetParent(parent, false);
            panel.localPosition = new Vector3(0f, 1.28f, 3.58f);
            panel.localRotation = Quaternion.Euler(7f, 180f, 0f);

            CreateShellPart(panel, "BH9_Aholo_ViewerPanel_Backplate", Vector3.zero, new Vector3(3.82f, 1.18f, 0.07f), hullMaterial);
            CreateShellPart(panel, "BH9_Aholo_ViewerPanel_Header", new Vector3(0f, 0.43f, -0.052f), new Vector3(3.48f, 0.13f, 0.05f), cyanMaterial);
            CreateShellPart(panel, "BH9_Aholo_ViewerPanel_ManifestLine", new Vector3(-0.72f, -0.18f, -0.052f), new Vector3(1.34f, 0.06f, 0.05f), greenMaterial);
            CreateShellPart(panel, "BH9_Aholo_ViewerPanel_SessionLine", new Vector3(0.72f, -0.18f, -0.052f), new Vector3(1.34f, 0.06f, 0.05f), amberMaterial);

            CreateExteriorBoardText(panel, "BH9_Aholo_ViewerPanel_Title", "AHOLO VIEWER", new Vector3(0f, 0.43f, -0.095f), 0.036f, 52, Color.Lerp(Color.white, cyan, 0.18f));
            CreateExteriorBoardText(panel, "BH9_Aholo_ViewerPanel_Subtitle", "SPLAT MANIFEST / SOURCE SAFE", new Vector3(0f, 0.11f, -0.095f), 0.021f, 31, green);
            CreateExteriorBoardText(panel, "BH9_Aholo_ViewerPanel_Status", "SESSION RUNTIME READY", new Vector3(0f, -0.23f, -0.095f), 0.021f, 31, amber);
        }

        private static void CreateMediaBeaconExteriorRig(Transform parent)
        {
            var root = new GameObject("BH9_Media_BeaconRig").transform;
            root.SetParent(parent, false);

            var magenta = new Color(1f, 0.24f, 0.82f);
            var cyan = new Color(0.18f, 0.95f, 1f);
            var amber = new Color(1f, 0.7f, 0.25f);
            var green = new Color(0.42f, 1f, 0.58f);
            var hull = CreateMaterial("Media Beacon Charcoal Hull", new Color(0.022f, 0.026f, 0.038f), magenta * 0.26f);
            var magentaGlow = CreateMaterial("Media Beacon Fuchsia Broadcast", magenta * 0.52f, magenta * 1.55f);
            var cyanGlow = CreateMaterial("Media Beacon Cyan Preview", cyan * 0.5f, cyan * 1.45f);
            var amberGlow = CreateMaterial("Media Beacon Amber Queue", amber * 0.54f, amber * 1.32f);
            var greenGlow = CreateMaterial("Media Beacon Green Published", green * 0.48f, green * 1.25f);
            var glass = CreateMaterial("Media Beacon Preview Glass", new Color(0.028f, 0.075f, 0.095f), cyan * 1.08f);

            CreateShellPart(root, "BH9_Media_BeaconSpine", new Vector3(0f, 1.02f, 0.12f), new Vector3(0.18f, 0.14f, 5.62f), hull);
            CreateShellPart(root, "BH9_Media_PortBroadcastBoom", new Vector3(-2.64f, 1.04f, 0.34f), new Vector3(0.12f, 0.12f, 4.42f), magentaGlow);
            CreateShellPart(root, "BH9_Media_StarboardBroadcastBoom", new Vector3(2.64f, 1.04f, 0.34f), new Vector3(0.12f, 0.12f, 4.42f), cyanGlow);
            CreateShellPart(root, "BH9_Media_PreviewArrayCrossbar", new Vector3(0f, 2.22f, 2.78f), new Vector3(5.65f, 0.1f, 0.12f), cyanGlow);

            var portFin = CreateShellPart(root, "BH9_Media_PortProjectionFin", new Vector3(-3.08f, 1.52f, 1.02f), new Vector3(0.1f, 1.95f, 2.42f), magentaGlow);
            portFin.transform.localRotation = Quaternion.Euler(0f, 0f, -11f);
            var starboardFin = CreateShellPart(root, "BH9_Media_StarboardProjectionFin", new Vector3(3.08f, 1.52f, 1.02f), new Vector3(0.1f, 1.95f, 2.42f), cyanGlow);
            starboardFin.transform.localRotation = Quaternion.Euler(0f, 0f, 11f);

            CreateShellPart(root, "BH9_Media_PrimePreviewBackplate", new Vector3(0f, 1.42f, 3.22f), new Vector3(3.74f, 1.48f, 0.06f), glass);
            CreateGatewayRing(root, "BH9_Media_PrimePreviewOuterCarrier", new Vector3(0f, 1.42f, 3.28f), 1.66f, 128, 0.052f, magentaGlow);
            CreateGatewayRing(root, "BH9_Media_PrimePreviewInnerCarrier", new Vector3(0f, 1.42f, 3.31f), 1.18f, 96, 0.032f, cyanGlow);
            CreateMediaPreviewTileGrid(root, magentaGlow, cyanGlow, amberGlow, greenGlow);

            CreateMediaQueueRail(root, amberGlow, cyanGlow, greenGlow);
            CreateGatewayRing(root, "BH9_Media_BroadcastPulse_Outer", new Vector3(0f, 3.02f, 0.42f), 0.82f, 112, 0.038f, magentaGlow);
            CreateGatewayRing(root, "BH9_Media_BroadcastPulse_Inner", new Vector3(0f, 3.02f, 0.45f), 0.48f, 80, 0.024f, cyanGlow);
            CreateShellPart(root, "BH9_Media_BroadcastMast", new Vector3(0f, 2.36f, 0.42f), new Vector3(0.08f, 1.25f, 0.08f), magentaGlow);

            var panel = new GameObject("BH9_Media_ExteriorBroadcastPanel").transform;
            panel.SetParent(root, false);
            panel.localPosition = new Vector3(0f, 1.18f, 3.78f);
            panel.localRotation = Quaternion.Euler(7f, 180f, 0f);
            CreateShellPart(panel, "BH9_Media_BroadcastPanel_Backplate", Vector3.zero, new Vector3(3.72f, 1.14f, 0.07f), hull);
            CreateShellPart(panel, "BH9_Media_BroadcastPanel_Header", new Vector3(0f, 0.42f, -0.052f), new Vector3(3.42f, 0.13f, 0.05f), magentaGlow);
            CreateShellPart(panel, "BH9_Media_BroadcastPanel_QueueLine", new Vector3(-0.74f, -0.18f, -0.052f), new Vector3(1.34f, 0.06f, 0.05f), amberGlow);
            CreateShellPart(panel, "BH9_Media_BroadcastPanel_PublishLine", new Vector3(0.74f, -0.18f, -0.052f), new Vector3(1.34f, 0.06f, 0.05f), greenGlow);
            CreateExteriorBoardText(panel, "BH9_Media_BroadcastPanel_Title", "MEDIA BEACON", new Vector3(0f, 0.42f, -0.095f), 0.037f, 54, Color.Lerp(Color.white, magenta, 0.2f));
            CreateExteriorBoardText(panel, "BH9_Media_BroadcastPanel_Subtitle", "PROMPT QUEUE / PREVIEW", new Vector3(0f, 0.1f, -0.095f), 0.022f, 32, cyan);
            CreateExteriorBoardText(panel, "BH9_Media_BroadcastPanel_Status", "PUBLISH READY", new Vector3(0f, -0.23f, -0.095f), 0.022f, 32, green);

            CreateExteriorPointLight(root, "BH9_Media_Fuchsia_BroadcastLight", new Vector3(-1.8f, 2.52f, 2.28f), magenta, 1.45f, 5.8f);
            CreateExteriorPointLight(root, "BH9_Media_Cyan_PreviewLight", new Vector3(1.8f, 2.32f, 2.52f), cyan, 1.3f, 5.4f);
            CreateExteriorPointLight(root, "BH9_Media_Amber_QueueLight", new Vector3(0f, 1.1f, -2.08f), amber, 1.0f, 4.6f);
        }

        private static void CreateMediaPreviewTileGrid(Transform parent, Material magentaMaterial, Material cyanMaterial, Material amberMaterial, Material greenMaterial)
        {
            for (var row = 0; row < 2; row++)
            {
                for (var column = 0; column < 4; column++)
                {
                    var material = ((row + column) % 4) switch
                    {
                        0 => magentaMaterial,
                        1 => cyanMaterial,
                        2 => amberMaterial,
                        _ => greenMaterial
                    };
                    var x = -1.08f + column * 0.72f;
                    var y = 1.62f - row * 0.42f;
                    CreateShellPart(parent, "BH9_Media_PreviewTile_" + row.ToString("00") + "_" + column.ToString("00"), new Vector3(x, y, 3.34f), new Vector3(0.48f, 0.24f, 0.035f), material);
                }
            }
        }

        private static void CreateMediaQueueRail(Transform parent, Material amberMaterial, Material cyanMaterial, Material greenMaterial)
        {
            CreateShellPart(parent, "BH9_Media_QueueRail", new Vector3(0f, 0.58f, -2.32f), new Vector3(3.35f, 0.08f, 0.08f), amberMaterial);
            for (var i = 0; i < 5; i++)
            {
                var x = -1.36f + i * 0.68f;
                var height = 0.28f + (i % 3) * 0.16f;
                var material = i == 4 ? greenMaterial : i % 2 == 0 ? amberMaterial : cyanMaterial;
                CreateShellPart(parent, "BH9_Media_QueuePacket_" + i.ToString("00"), new Vector3(x, 0.77f + height * 0.5f, -2.3f), new Vector3(0.34f, height, 0.08f), material);
            }
        }

        private static void CreateAvatarSilhouette(Transform parent, Vector3 localCenter, Material bodyMaterial, Material accentMaterial, float scale = 1f)
        {
            var root = new GameObject("BH9_Avatar_Silhouette").transform;
            root.SetParent(parent, false);
            root.localPosition = localCenter;
            root.localScale = Vector3.one * Mathf.Max(0.1f, scale);

            CreateShellPart(root, "BH9_Avatar_Silhouette_Head", new Vector3(0f, 0.33f, -0.055f), new Vector3(0.26f, 0.26f, 0.045f), accentMaterial);
            CreateShellPart(root, "BH9_Avatar_Silhouette_Torso", new Vector3(0f, -0.05f, -0.055f), new Vector3(0.34f, 0.52f, 0.045f), bodyMaterial);
            CreateShellPart(root, "BH9_Avatar_Silhouette_Shoulders", new Vector3(0f, 0.1f, -0.06f), new Vector3(0.78f, 0.14f, 0.04f), bodyMaterial);
            CreateShellPart(root, "BH9_Avatar_Silhouette_Spine", new Vector3(0f, -0.44f, -0.06f), new Vector3(0.12f, 0.44f, 0.04f), accentMaterial);
            CreateShellPart(root, "BH9_Avatar_Silhouette_LeftRig", new Vector3(-0.52f, -0.06f, -0.06f), new Vector3(0.08f, 0.82f, 0.04f), accentMaterial);
            CreateShellPart(root, "BH9_Avatar_Silhouette_RightRig", new Vector3(0.52f, -0.06f, -0.06f), new Vector3(0.08f, 0.82f, 0.04f), accentMaterial);
        }

        private static void CreateAvatarExteriorLight(Transform parent, string name, Vector3 localPosition, Color color, float intensity, float range)
        {
            CreateExteriorPointLight(parent, name, localPosition, color, intensity, range);
        }

        private static void CreateExteriorPointLight(Transform parent, string name, Vector3 localPosition, Color color, float intensity, float range)
        {
            var lightObject = new GameObject(name);
            lightObject.transform.SetParent(parent, false);
            lightObject.transform.localPosition = localPosition;
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }

        private static void CreatePanelBank(Transform parent, FleetNode node, Color accentColor)
        {
            var panelIds = node?.panelIds;
            if (panelIds == null || panelIds.Length == 0)
            {
                return;
            }

            if (IsJanusGatewayNode(node))
            {
                CreateJanusBridgePanelBank(parent, node, accentColor);
                return;
            }

            if (IsOverwatchNode(node))
            {
                CreateOverwatchBoardRoomPanelBank(parent, node, accentColor);
                return;
            }

            if (IsQuestNode(node))
            {
                CreateQuestTaskBayPanelBank(parent, node, accentColor);
                return;
            }

            if (IsAvatarNode(node))
            {
                CreateAvatarFoundryPanelBank(parent, node, accentColor);
                return;
            }

            if (IsAholoNode(node))
            {
                CreateAholoObservatoryPanelBank(parent, node, accentColor);
                return;
            }

            if (IsMediaNode(node))
            {
                CreateMediaBeaconPanelBank(parent, node, accentColor);
                return;
            }

            var panelCount = Mathf.Min(panelIds.Length, 4);
            for (var i = 0; i < panelCount; i++)
            {
                var x = -2.58f + i * 1.72f;
                var panel = InstantiatePrefab(LoadPrefab(i % 2 == 0 ? ScreenAngle : Screen02), parent, "BH9_InteriorPanel_" + SanitizeName(panelIds[i]));
                if (panel != null)
                {
                    RemoveRuntimeConflicts(panel);
                    FitToBounds(panel.transform, 1.08f, new Vector3(x, 1.35f, -2.72f));
                    panel.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                }

                CreateInteriorPanelCard(parent, node, panelIds[i], i, new Vector3(x, 1.46f, -2.64f), accentColor);
            }
        }

        private static void CreateJanusBridgePanelBank(Transform parent, FleetNode node, Color accentColor)
        {
            CreateJanusBridgePanelCard(
                parent,
                "route-map",
                "ROUTE MAP",
                "JANUS -> OVERWATCH",
                "NEXT QUEST RELAY",
                "PREV LUMINA",
                "RESET ROUTE READY",
                0,
                new Vector3(-1.72f, 1.66f, -2.64f),
                accentColor,
                true);
            CreateJanusBridgePanelCard(
                parent,
                "phone-bridge-health",
                "PHONE BRIDGE",
                "LINKED",
                "1 UNITY CLIENT",
                "WS ACK + FILE GUARD",
                "SAFE VISUAL PATH",
                1,
                new Vector3(1.72f, 1.66f, -2.64f),
                accentColor,
                false);
            CreateJanusBridgePanelCard(
                parent,
                "command-log",
                "COMMAND LOG",
                "FOCUS OK",
                "ENTER INTERIOR OK",
                "DUPLICATE POLL IGNORED",
                "NO MUTATION AUTHORITY",
                2,
                new Vector3(-1.72f, 0.64f, -2.64f),
                accentColor,
                false);
            CreateJanusBridgePanelCard(
                parent,
                "selected-node",
                "SELECTED NODE",
                node?.DisplayLabel?.ToUpperInvariant() ?? "JANUS GATE",
                "GAME SPATIAL INTERFACE",
                "4 ROOMS / 4 PANELS",
                "INTERIOR ACTIVE",
                3,
                new Vector3(1.72f, 0.64f, -2.64f),
                accentColor,
                false);
        }

        private static void CreateOverwatchBoardRoomPanelBank(Transform parent, FleetNode node, Color accentColor)
        {
            CreateOverwatchCommandTable(parent, accentColor);
            CreateJanusBridgePanelCard(
                parent,
                "lane-counts",
                "BH9 BOARD",
                "47 / 0 / 1 / 17",
                "BACKLOG READY ACTIVE DONE",
                "ACTIVE CARD 1",
                "CACHED BOARD SNAPSHOT",
                0,
                new Vector3(-1.72f, 1.66f, -2.64f),
                accentColor,
                false);
            CreateJanusBridgePanelCard(
                parent,
                "active-card",
                "ACTIVE CARD",
                "OVERWATCH INTERIOR",
                "P0 RED / IN PROGRESS",
                "NO TITLE OVERFLOW",
                "PHONE + DESKTOP READY",
                1,
                new Vector3(1.72f, 1.66f, -2.64f),
                accentColor,
                false);
            CreateJanusBridgePanelCard(
                parent,
                "review-gate",
                "REVIEW GATE",
                "EXTERIOR BUILD 31 OK",
                "INTERIOR PROOF ACTIVE",
                "SCREENSHOT REQUIRED",
                "ACCEPT AFTER VISUAL PASS",
                2,
                new Vector3(-1.72f, 0.64f, -2.64f),
                accentColor,
                false);
            CreateJanusBridgePanelCard(
                parent,
                "event-stream",
                "EVENT STREAM",
                "WS ACK LINKED",
                "1 UNITY CLIENT",
                "FILE DUPLICATES SKIP",
                "READ ONLY BOARD VIEW",
                3,
                new Vector3(1.72f, 0.64f, -2.64f),
                accentColor,
                false);
        }

        private static void CreateOverwatchCommandTable(Transform parent, Color accentColor)
        {
            var cyan = new Color(0.24f, 0.95f, 1f);
            var green = new Color(0.42f, 1f, 0.58f);
            var gold = new Color(1f, 0.76f, 0.34f);
            var violet = new Color(0.72f, 0.62f, 1f);
            var tableMaterial = CreateInteriorKitMaterial("Overwatch Boardroom Command Table", ConsoleGroup, new Color(0.018f, 0.026f, 0.036f), accentColor * 0.28f, accentColor, 0.12f);
            var rimMaterial = CreateInteriorKitMaterial("Overwatch Boardroom Table Rim", HoloScreen, new Color(0.03f, 0.13f, 0.15f), cyan * 1.15f, cyan, 0.18f);

            CreateShellPart(parent, "BH9_Overwatch_CommandTable", new Vector3(0f, 0.27f, -1.42f), new Vector3(3.75f, 0.18f, 1.18f), tableMaterial);
            CreateShellPart(parent, "BH9_Overwatch_CommandTable_Rim", new Vector3(0f, 0.39f, -1.42f), new Vector3(3.92f, 0.04f, 1.3f), rimMaterial);
            CreateShellPart(parent, "BH9_Overwatch_Table_Backlog", new Vector3(-1.35f, 0.45f, -1.42f), new Vector3(0.54f, 0.06f, 0.82f), CreateMaterial("Overwatch Table Backlog", cyan * 0.55f, cyan * 1.3f));
            CreateShellPart(parent, "BH9_Overwatch_Table_Ready", new Vector3(-0.45f, 0.45f, -1.42f), new Vector3(0.54f, 0.06f, 0.42f), CreateMaterial("Overwatch Table Ready", green * 0.55f, green * 1.2f));
            CreateShellPart(parent, "BH9_Overwatch_Table_Active", new Vector3(0.45f, 0.45f, -1.42f), new Vector3(0.54f, 0.065f, 0.66f), CreateMaterial("Overwatch Table Active", gold * 0.58f, gold * 1.45f));
            CreateShellPart(parent, "BH9_Overwatch_Table_Done", new Vector3(1.35f, 0.45f, -1.42f), new Vector3(0.54f, 0.06f, 0.72f), CreateMaterial("Overwatch Table Done", violet * 0.58f, violet * 1.25f));
        }

        private static void CreateQuestTaskBayPanelBank(Transform parent, FleetNode node, Color accentColor)
        {
            CreateQuestTaskBayWorkbench(parent, accentColor);
            CreateQuestTaskBayPanelCard(
                parent,
                "ready-tasks",
                "READY TASKS",
                "44 BACKLOG",
                "1 ACTIVE / 20 DONE",
                "NEXT UP QUEUE",
                "PHONE FOCUS OK",
                0,
                new Vector3(-1.36f, 1.72f, -2.48f),
                accentColor);
            CreateQuestTaskBayPanelCard(
                parent,
                "blocked-tasks",
                "BLOCKER RACK",
                "NO HARD BLOCK",
                "WATCH LIST CLEAR",
                "REVIEW BEFORE DONE",
                "AMBER CAPSULES",
                1,
                new Vector3(1.36f, 1.72f, -2.48f),
                accentColor);
            CreateQuestTaskBayPanelCard(
                parent,
                "handoff",
                "HANDOFF",
                "QUEST -> LORE",
                "NEXT SHIP ROUTE",
                "RELAY AIRLOCK",
                "PHONE READY",
                2,
                new Vector3(-1.36f, 0.96f, -2.48f),
                accentColor);
            CreateQuestTaskBayPanelCard(
                parent,
                "quest-summary",
                "TASK LOGISTICS",
                "CACHED SNAPSHOT",
                "READY / BLOCKED",
                "DRAIN BOARD WAVE",
                "PANEL SWAP OK",
                3,
                new Vector3(1.36f, 0.96f, -2.48f),
                accentColor);
        }

        private static void CreateAvatarFoundryPanelBank(Transform parent, FleetNode node, Color accentColor)
        {
            CreateAvatarFoundryInteriorHeroBay(parent, accentColor);
            CreateQuestTaskBayPanelCard(
                parent,
                "avatar-identity-status",
                "IDENTITY",
                "CALDER / HAPA",
                "SHEET LINKED",
                "FALLBACK SILHOUETTE",
                "SAFE LOCAL VIEW",
                0,
                new Vector3(-1.68f, 1.72f, -2.48f),
                accentColor,
                0.84f);
            CreateQuestTaskBayPanelCard(
                parent,
                "avatar-rig-readiness",
                "RIGS",
                "3 RIGS READY",
                "BODY / VOICE / MOTION",
                "PHONE INSPECT OK",
                "NO ASSET MUTATION",
                1,
                new Vector3(1.68f, 1.72f, -2.48f),
                accentColor,
                0.84f);
            CreateQuestTaskBayPanelCard(
                parent,
                "avatar-crew-stations",
                "CREW",
                "4 ROLES",
                "PILOT / LORE / MEDIA",
                "ASSIGNMENT MAP",
                "DESKTOP + PHONE",
                2,
                new Vector3(-1.68f, 0.94f, -2.48f),
                accentColor,
                0.84f);
            CreateQuestTaskBayPanelCard(
                parent,
                "avatar-portrait-assets",
                "PORTRAIT",
                "LIGHTBOX READY",
                "SILHOUETTE FALLBACK",
                "REVIEW BEFORE PROMOTE",
                "LOCAL PROOF",
                3,
                new Vector3(1.68f, 0.94f, -2.48f),
                accentColor,
                0.84f);
        }

        private static void CreateAholoObservatoryPanelBank(Transform parent, FleetNode node, Color accentColor)
        {
            CreateAholoInteriorHeroStage(parent, accentColor);
            CreateQuestTaskBayPanelCard(
                parent,
                "aholo-source-asset",
                "SOURCE ASSET",
                "SPLAT ASSET V1",
                "LOCAL PATH + HASH",
                "NO HEAVY FILE COPY",
                "INSPECT SOURCE",
                0,
                new Vector3(-1.22f, 1.72f, -2.48f),
                accentColor,
                0.74f);
            CreateQuestTaskBayPanelCard(
                parent,
                "aholo-viewer-controls",
                "VIEWER CTRL",
                "ROTATE / ZOOM",
                "CANVAS PREVIEW",
                "PHONE + DESKTOP",
                "FOCUS ASSET",
                1,
                new Vector3(1.22f, 1.72f, -2.48f),
                accentColor,
                0.74f);
            CreateQuestTaskBayPanelCard(
                parent,
                "aholo-lod-status",
                "LOD STATUS",
                ".SPLAT .PLY OK",
                ".SPZ .KSPLAT CONTRACT",
                "TRANSFORM SAFE",
                "REVIEW LOD",
                2,
                new Vector3(-1.22f, 0.94f, -2.48f),
                accentColor,
                0.74f);
            CreateQuestTaskBayPanelCard(
                parent,
                "aholo-publication-gate",
                "PUBLICATION",
                "SESSION RUNTIME",
                "EMBED URL READY",
                "TOKEN OUT OF SOURCE",
                "OPEN SESSION",
                3,
                new Vector3(1.22f, 0.94f, -2.48f),
                accentColor,
                0.74f);
        }

        private static void CreateMediaBeaconPanelBank(Transform parent, FleetNode node, Color accentColor)
        {
            CreateMediaInteriorHeroStage(parent, accentColor);
            CreateQuestTaskBayPanelCard(
                parent,
                "clip-queue",
                "CLIP QUEUE",
                "3 READY",
                "THUMBS + PROMPTS",
                "LOCAL STORE",
                "NEXT CLIP",
                0,
                new Vector3(-1.22f, 1.72f, -2.48f),
                accentColor,
                0.74f);
            CreateQuestTaskBayPanelCard(
                parent,
                "stem-state",
                "STEMS",
                "A/V SPLIT",
                "OFFLINE FALLBACK",
                "REVIEW MIX",
                "SAFE PREVIEW",
                1,
                new Vector3(1.22f, 1.72f, -2.48f),
                accentColor,
                0.74f);
            CreateQuestTaskBayPanelCard(
                parent,
                "capture-route",
                "CAPTURE",
                "ROUTE READY",
                "PHONE + DESKTOP",
                "SCREEN GRAB",
                "OPEN PREVIEW",
                2,
                new Vector3(-1.22f, 0.94f, -2.48f),
                accentColor,
                0.74f);
            CreateQuestTaskBayPanelCard(
                parent,
                "publication-status",
                "PUBLISH",
                "DRAFT HOLD",
                "TOKEN OUT SOURCE",
                "APPROVAL GATE",
                "SHIP READY",
                3,
                new Vector3(1.22f, 0.94f, -2.48f),
                accentColor,
                0.74f);
        }

        private static void CreateAvatarFoundryInteriorHeroBay(Transform parent, Color accentColor)
        {
            var rose = new Color(1f, 0.48f, 0.82f);
            var cyan = new Color(0.22f, 0.98f, 1f);
            var violet = new Color(0.74f, 0.62f, 1f);
            var bay = CreateInteriorKitMaterial("Avatar Interior Bay Deck", ConsoleGroup, new Color(0.025f, 0.03f, 0.038f), cyan * 0.24f, cyan, 0.12f, KitMaterialFloor);
            var roseGlow = CreateInteriorKitMaterial("Avatar Interior Rose Identity", HoloScreen, rose * 0.5f, rose * 1.55f, rose, 0.2f, KitMaterialForceField02);
            var cyanGlow = CreateInteriorKitMaterial("Avatar Interior Cyan Rig", HoloScreen, cyan * 0.5f, cyan * 1.45f, cyan, 0.18f, KitMaterialForceField01);
            var violetGlow = CreateInteriorKitMaterial("Avatar Interior Violet Crew", HoloScreen, violet * 0.48f, violet * 1.25f, violet, 0.16f, KitMaterialHudVisor);

            CreateShellPart(parent, "BH9_Avatar_InteriorHeroDeck", new Vector3(0f, 0.18f, -1.08f), new Vector3(1.12f, 0.1f, 0.56f), bay);
            CreateShellPart(parent, "BH9_Avatar_InteriorHeroDeck_Rim", new Vector3(0f, 0.25f, -1.08f), new Vector3(1.26f, 0.028f, 0.62f), cyanGlow);
            CreateShellPart(parent, "BH9_Avatar_InteriorRigLeft", new Vector3(-0.48f, 0.68f, -1.14f), new Vector3(0.045f, 0.68f, 0.045f), cyanGlow);
            CreateShellPart(parent, "BH9_Avatar_InteriorRigRight", new Vector3(0.48f, 0.68f, -1.14f), new Vector3(0.045f, 0.68f, 0.045f), cyanGlow);
            CreateShellPart(parent, "BH9_Avatar_InteriorRigTop", new Vector3(0f, 1.03f, -1.14f), new Vector3(1.02f, 0.04f, 0.052f), roseGlow);
            CreateShellPart(parent, "BH9_Avatar_InteriorDisplayColumn", new Vector3(0f, 0.66f, -1.14f), new Vector3(0.1f, 0.68f, 0.1f), violetGlow);
            CreateGatewayRing(parent, "BH9_Avatar_InteriorPortraitRing", new Vector3(0f, 1.1f, -2.08f), 0.36f, 80, 0.016f, roseGlow);
            CreateGatewayRing(parent, "BH9_Avatar_InteriorRigRing", new Vector3(0f, 1.1f, -2.1f), 0.24f, 64, 0.012f, cyanGlow);
            CreateAvatarSilhouette(parent, new Vector3(0f, 1.1f, -2.14f), roseGlow, cyanGlow, 0.48f);
            CreateShellPart(parent, "BH9_Avatar_InteriorAssetReadyChip", new Vector3(-0.36f, 0.36f, -0.98f), new Vector3(0.22f, 0.07f, 0.13f), roseGlow);
            CreateShellPart(parent, "BH9_Avatar_InteriorRigReadyChip", new Vector3(0f, 0.36f, -0.93f), new Vector3(0.22f, 0.07f, 0.13f), cyanGlow);
            CreateShellPart(parent, "BH9_Avatar_InteriorCrewReadyChip", new Vector3(0.36f, 0.36f, -0.98f), new Vector3(0.22f, 0.07f, 0.13f), violetGlow);
            CreateAvatarExteriorLight(parent, "BH9_Avatar_InteriorRoseKey", new Vector3(-1.2f, 2.18f, -1.85f), rose, 1.65f, 4.2f);
            CreateAvatarExteriorLight(parent, "BH9_Avatar_InteriorCyanFill", new Vector3(1.2f, 2.05f, -0.62f), cyan, 1.35f, 3.8f);
        }

        private static void CreateAholoInteriorHeroStage(Transform parent, Color accentColor)
        {
            var cyan = new Color(0.22f, 0.98f, 1f);
            var magenta = new Color(1f, 0.46f, 0.86f);
            var green = new Color(0.48f, 1f, 0.68f);
            var amber = new Color(1f, 0.72f, 0.28f);
            var tableMaterial = CreateInteriorKitMaterial("Aholo Interior Holo Table Deck", HoloTable03, new Color(0.02f, 0.034f, 0.042f), cyan * 0.34f, cyan, 0.12f, KitMaterialFloor);
            var cyanGlow = CreateInteriorKitMaterial("Aholo Interior Projection Cyan", HoloScreen, cyan * 0.48f, cyan * 1.42f, cyan, 0.16f, KitMaterialForceField01);
            var magentaGlow = CreateInteriorKitMaterial("Aholo Interior Splat Magenta", HoloRing, magenta * 0.48f, magenta * 1.32f, magenta, 0.16f, KitMaterialHudVisor);
            var greenGlow = CreateInteriorKitMaterial("Aholo Interior Manifest Green", PanelRectangularScreen03, green * 0.44f, green * 1.24f, green, 0.14f, KitMaterialRectangularScreenB);
            var amberGlow = CreateInteriorKitMaterial("Aholo Interior Publication Amber", PanelButtonCode, amber * 0.46f, amber * 1.22f, amber, 0.14f, KitMaterialTargetYellow);

            CreateShellPart(parent, "BH9_Aholo_InteriorStageDeck", new Vector3(0f, 0.18f, -1.08f), new Vector3(1.42f, 0.1f, 0.82f), tableMaterial);
            CreateShellPart(parent, "BH9_Aholo_InteriorStageDeck_Rim", new Vector3(0f, 0.27f, -1.08f), new Vector3(1.58f, 0.03f, 0.96f), cyanGlow);
            CreateShellPart(parent, "BH9_Aholo_InteriorSourceRail", new Vector3(-0.72f, 0.43f, -0.92f), new Vector3(0.36f, 0.055f, 0.72f), greenGlow);
            CreateShellPart(parent, "BH9_Aholo_InteriorLodRail", new Vector3(0f, 0.45f, -0.88f), new Vector3(0.36f, 0.06f, 0.82f), magentaGlow);
            CreateShellPart(parent, "BH9_Aholo_InteriorPublicationRail", new Vector3(0.72f, 0.43f, -0.92f), new Vector3(0.36f, 0.055f, 0.72f), amberGlow);
            CreateGatewayRing(parent, "BH9_Aholo_InteriorProjectionOuter", new Vector3(0f, 1.13f, -1.92f), 0.42f, 80, 0.018f, cyanGlow);
            CreateGatewayRing(parent, "BH9_Aholo_InteriorProjectionInner", new Vector3(0f, 1.13f, -1.94f), 0.26f, 64, 0.012f, magentaGlow);
            CreateAholoSplatCloud(parent, new Vector3(0f, 1.13f, -1.96f), cyanGlow, magentaGlow, greenGlow);
            CreateExteriorPointLight(parent, "BH9_Aholo_InteriorCyanFill", new Vector3(0f, 2.05f, -1.35f), cyan, 1.2f, 3.8f);
            CreateExteriorPointLight(parent, "BH9_Aholo_InteriorAmberConsole", new Vector3(1.25f, 1.64f, 0.18f), amber, 0.75f, 3.2f);
        }

        private static void CreateMediaInteriorHeroStage(Transform parent, Color accentColor)
        {
            var magenta = new Color(1f, 0.24f, 0.82f);
            var cyan = new Color(0.18f, 0.95f, 1f);
            var amber = new Color(1f, 0.7f, 0.25f);
            var green = new Color(0.42f, 1f, 0.58f);
            var tableMaterial = CreateInteriorKitMaterial("Media Interior Edit Desk", ConsoleGroup, new Color(0.024f, 0.028f, 0.038f), magenta * 0.3f, magenta, 0.12f, KitMaterialFloor);
            var previewMaterial = CreateInteriorKitMaterial("Media Interior Preview Wall", TvBigScreen, new Color(0.012f, 0.02f, 0.03f), cyan * 0.24f, cyan, 0.1f, KitMaterialRectangularScreenA);
            var magentaGlow = CreateInteriorKitMaterial("Media Interior Clip Magenta", HoloScreen, magenta * 0.48f, magenta * 1.32f, magenta, 0.16f, KitMaterialHudVisor);
            var cyanGlow = CreateInteriorKitMaterial("Media Interior Preview Cyan", HoloScreen, cyan * 0.48f, cyan * 1.36f, cyan, 0.18f, KitMaterialRectangularScreenB);
            var amberGlow = CreateInteriorKitMaterial("Media Interior Queue Amber", PanelButtonCode, amber * 0.46f, amber * 1.22f, amber, 0.14f, KitMaterialTargetOrange);
            var greenGlow = CreateInteriorKitMaterial("Media Interior Publish Green", PanelRectangularScreen03, green * 0.44f, green * 1.18f, green, 0.14f, KitMaterialTargetBlue);

            CreateShellPart(parent, "BH9_Media_InteriorEditDesk", new Vector3(0f, 0.2f, -1.08f), new Vector3(1.54f, 0.11f, 0.86f), tableMaterial);
            CreateShellPart(parent, "BH9_Media_InteriorEditDesk_Rim", new Vector3(0f, 0.29f, -1.08f), new Vector3(1.72f, 0.035f, 1.02f), magentaGlow);
            CreateShellPart(parent, "BH9_Media_InteriorPreviewWall", new Vector3(0f, 1.44f, -2.3f), new Vector3(1.14f, 0.5f, 0.024f), previewMaterial);
            CreateShellPart(parent, "BH9_Media_InteriorPreviewHeader", new Vector3(0f, 1.78f, -2.34f), new Vector3(1.34f, 0.055f, 0.028f), cyanGlow);
            CreateGatewayRing(parent, "BH9_Media_InteriorPreviewCarrier", new Vector3(0f, 1.34f, -2.38f), 0.62f, 96, 0.018f, cyanGlow);
            CreateGatewayRing(parent, "BH9_Media_InteriorRecordPulse", new Vector3(0f, 1.34f, -2.4f), 0.34f, 72, 0.012f, magentaGlow);
            CreateMediaStudioPreviewTiles(parent, magentaGlow, cyanGlow, amberGlow, greenGlow);

            CreateShellPart(parent, "BH9_Media_InteriorQueueRail", new Vector3(-0.58f, 0.42f, -0.76f), new Vector3(0.44f, 0.06f, 0.82f), amberGlow);
            CreateShellPart(parent, "BH9_Media_InteriorStemRail", new Vector3(0f, 0.44f, -0.72f), new Vector3(0.2f, 0.035f, 0.48f), cyanGlow);
            CreateShellPart(parent, "BH9_Media_InteriorPublishRail", new Vector3(0.58f, 0.42f, -0.76f), new Vector3(0.44f, 0.06f, 0.82f), greenGlow);
            CreateShellPart(parent, "BH9_Media_InteriorCaptureGate", new Vector3(0f, 0.78f, 0.78f), new Vector3(1.28f, 0.08f, 0.22f), magentaGlow);
            CreateExteriorPointLight(parent, "BH9_Media_InteriorFuchsiaKey", new Vector3(-1.15f, 2.05f, -1.58f), magenta, 1.22f, 3.8f);
            CreateExteriorPointLight(parent, "BH9_Media_InteriorCyanPreviewFill", new Vector3(1.15f, 2.08f, -1.7f), cyan, 1.12f, 3.8f);
            CreateExteriorPointLight(parent, "BH9_Media_InteriorAmberConsole", new Vector3(0f, 1.28f, 0.35f), amber, 0.72f, 3.2f);
        }

        private static void CreateMediaStudioPreviewTiles(Transform parent, Material magentaMaterial, Material cyanMaterial, Material amberMaterial, Material greenMaterial)
        {
            for (var row = 0; row < 2; row++)
            {
                for (var column = 0; column < 3; column++)
                {
                    var material = ((row + column) % 4) switch
                    {
                        0 => magentaMaterial,
                        1 => cyanMaterial,
                        2 => amberMaterial,
                        _ => greenMaterial
                    };
                    var x = -0.46f + column * 0.46f;
                    var y = 1.46f - row * 0.27f;
                    CreateShellPart(parent, "BH9_Media_InteriorPreviewTile_" + row.ToString("00") + "_" + column.ToString("00"), new Vector3(x, y, -2.43f), new Vector3(0.28f, 0.14f, 0.024f), material);
                }
            }
        }

        private static void CreateAholoInteriorTexturedObservatoryAccents(Transform parent, Color accentColor)
        {
            var cyan = new Color(0.22f, 0.98f, 1f);
            var magenta = new Color(1f, 0.46f, 0.86f);
            var green = new Color(0.48f, 1f, 0.68f);
            var amber = new Color(1f, 0.72f, 0.28f);
            var deckMaterial = CreateInteriorKitMaterial("Aholo Interior Textured Deck Inlay", InteriorGrid01, new Color(0.026f, 0.035f, 0.044f), cyan * 0.2f, cyan, 0.08f, KitMaterialFloor);
            var glassMaterial = CreateInteriorKitMaterial("Aholo Interior Textured Viewer Glass", HoloWindow, new Color(0.022f, 0.07f, 0.08f), cyan * 0.44f, cyan, 0.16f, KitMaterialGlassBlue);
            var manifestMaterial = CreateInteriorKitMaterial("Aholo Interior Textured Manifest Rail", PanelRectangularScreen03, new Color(0.03f, 0.06f, 0.05f), green * 0.34f, green, 0.12f, KitMaterialRectangularScreenB);
            var lodMaterial = CreateInteriorKitMaterial("Aholo Interior Textured LOD Rail", PanelCircularScreen02, new Color(0.05f, 0.038f, 0.06f), magenta * 0.3f, magenta, 0.12f, KitMaterialCircularScreenA);
            var gateMaterial = CreateInteriorKitMaterial("Aholo Interior Textured Gate Rail", PanelButtonCode, new Color(0.06f, 0.045f, 0.028f), amber * 0.32f, amber, 0.12f, KitMaterialTargetYellow);

            CreateShellPart(parent, "BH9_Aholo_Interior_TexturedDeckRunway", new Vector3(0f, 0.032f, -0.44f), new Vector3(2.18f, 0.024f, 2.32f), deckMaterial);
            CreateShellPart(parent, "BH9_Aholo_Interior_TexturedViewerGlass", new Vector3(0f, 1.34f, -2.56f), new Vector3(1.16f, 0.56f, 0.028f), glassMaterial);
            CreateShellPart(parent, "BH9_Aholo_Interior_TexturedManifestSpine", new Vector3(-2.92f, 1.14f, -0.88f), new Vector3(0.06f, 1.36f, 1.72f), manifestMaterial);
            CreateShellPart(parent, "BH9_Aholo_Interior_TexturedLodSpine", new Vector3(2.92f, 1.14f, -0.88f), new Vector3(0.06f, 1.36f, 1.72f), lodMaterial);
            CreateShellPart(parent, "BH9_Aholo_Interior_TexturedPublicationGate", new Vector3(0f, 0.72f, 0.98f), new Vector3(1.36f, 0.08f, 0.22f), gateMaterial);
            CreateGatewayRing(parent, "BH9_Aholo_Interior_TexturedPreviewHalo", new Vector3(0f, 1.34f, -2.6f), 0.52f, 96, 0.018f, glassMaterial);
            CreateShellPart(parent, "BH9_Aholo_Interior_TexturedSourceChip", new Vector3(-0.58f, 0.38f, -0.42f), new Vector3(0.36f, 0.08f, 0.18f), manifestMaterial);
            CreateShellPart(parent, "BH9_Aholo_Interior_TexturedLodChip", new Vector3(0f, 0.4f, -0.34f), new Vector3(0.36f, 0.08f, 0.18f), lodMaterial);
            CreateShellPart(parent, "BH9_Aholo_Interior_TexturedPublishChip", new Vector3(0.58f, 0.38f, -0.42f), new Vector3(0.36f, 0.08f, 0.18f), gateMaterial);
        }

        private static void CreateMediaInteriorTexturedStudioAccents(Transform parent, Color accentColor)
        {
            var magenta = new Color(1f, 0.24f, 0.82f);
            var cyan = new Color(0.18f, 0.95f, 1f);
            var amber = new Color(1f, 0.7f, 0.25f);
            var green = new Color(0.42f, 1f, 0.58f);
            var deckMaterial = CreateInteriorKitMaterial("Media Interior Textured Deck Inlay", InteriorGrid01, new Color(0.026f, 0.032f, 0.044f), cyan * 0.2f, cyan, 0.08f, KitMaterialFloor);
            var previewMaterial = CreateInteriorKitMaterial("Media Interior Textured Preview Backplane", TvBigScreen, new Color(0.012f, 0.02f, 0.028f), cyan * 0.24f, cyan, 0.1f, KitMaterialRectangularScreenC);
            var queueMaterial = CreateInteriorKitMaterial("Media Interior Textured Queue Strip", PanelRectangularScreen03, new Color(0.064f, 0.045f, 0.026f), amber * 0.32f, amber, 0.12f, KitMaterialTargetOrange);
            var publishMaterial = CreateInteriorKitMaterial("Media Interior Textured Publish Strip", PanelButtonCode, new Color(0.032f, 0.062f, 0.04f), green * 0.32f, green, 0.12f, KitMaterialTargetBlue);
            var conduitMaterial = CreateInteriorKitMaterial("Media Interior Textured Render Conduit", InteriorWallPipes02, new Color(0.034f, 0.04f, 0.052f), magenta * 0.34f, magenta, 0.12f, KitMaterialWall20Decals);
            var glassMaterial = CreateInteriorKitMaterial("Media Interior Textured Capture Glass", HoloWindow, new Color(0.01f, 0.028f, 0.036f), cyan * 0.28f, cyan, 0.1f, KitMaterialGlassBlue);

            CreateShellPart(parent, "BH9_Media_Interior_TexturedPreviewBackplane", new Vector3(0f, 1.36f, -2.6f), new Vector3(1.92f, 1.46f, 0.036f), previewMaterial);
            CreateShellPart(parent, "BH9_Media_Interior_TexturedPreviewTopTrim", new Vector3(0f, 2.04f, -2.64f), new Vector3(2.02f, 0.08f, 0.03f), conduitMaterial);
            CreateShellPart(parent, "BH9_Media_Interior_TexturedPreviewBottomTrim", new Vector3(0f, 0.68f, -2.64f), new Vector3(2.02f, 0.08f, 0.03f), conduitMaterial);
            CreateShellPart(parent, "BH9_Media_Interior_TexturedDeckRunway", new Vector3(0f, 0.032f, -0.44f), new Vector3(2.28f, 0.026f, 2.4f), deckMaterial);
            CreateShellPart(parent, "BH9_Media_Interior_TexturedQueueLane", new Vector3(-0.72f, 0.36f, -0.5f), new Vector3(0.48f, 0.055f, 1.08f), queueMaterial);
            CreateShellPart(parent, "BH9_Media_Interior_TexturedStemLane", new Vector3(0f, 0.38f, -0.44f), new Vector3(0.18f, 0.032f, 0.62f), glassMaterial);
            CreateShellPart(parent, "BH9_Media_Interior_TexturedPublishLane", new Vector3(0.72f, 0.36f, -0.5f), new Vector3(0.48f, 0.055f, 1.08f), publishMaterial);
            CreateShellPart(parent, "BH9_Media_Interior_TexturedCaptureGlass", new Vector3(0f, 1.16f, -2.08f), new Vector3(0.62f, 0.24f, 0.018f), glassMaterial);
            CreateShellPart(parent, "BH9_Media_Interior_TexturedPortConduit", new Vector3(-3.12f, 1.34f, -0.8f), new Vector3(0.06f, 1.42f, 1.82f), conduitMaterial);
            CreateShellPart(parent, "BH9_Media_Interior_TexturedStarboardConduit", new Vector3(3.12f, 1.34f, -0.8f), new Vector3(0.06f, 1.42f, 1.82f), conduitMaterial);
            CreateGatewayRing(parent, "BH9_Media_Interior_TexturedPreviewHalo", new Vector3(0f, 1.36f, -2.67f), 0.52f, 96, 0.018f, glassMaterial);
            CreateShellPart(parent, "BH9_Media_Interior_TexturedClipChip", new Vector3(-0.58f, 0.42f, -1.08f), new Vector3(0.32f, 0.08f, 0.18f), queueMaterial);
            CreateShellPart(parent, "BH9_Media_Interior_TexturedStemChip", new Vector3(0f, 0.44f, -1.0f), new Vector3(0.32f, 0.08f, 0.18f), glassMaterial);
            CreateShellPart(parent, "BH9_Media_Interior_TexturedPublishChip", new Vector3(0.58f, 0.42f, -1.08f), new Vector3(0.32f, 0.08f, 0.18f), publishMaterial);
        }

        private static void CreateQuestTaskBayWorkbench(Transform parent, Color accentColor)
        {
            var amber = new Color(1f, 0.72f, 0.28f);
            var cyan = new Color(0.24f, 0.95f, 1f);
            var green = new Color(0.42f, 1f, 0.58f);
            var red = new Color(1f, 0.42f, 0.34f);
            var tableMaterial = CreateInteriorKitMaterial("Quest Task Bay Workbench", ConsoleGroup, new Color(0.025f, 0.026f, 0.03f), amber * 0.32f, amber, 0.14f);
            var rimMaterial = CreateInteriorKitMaterial("Quest Task Bay Workbench Rim", HoloScreen, new Color(0.12f, 0.09f, 0.035f), amber * 1.25f, amber, 0.18f);

            CreateShellPart(parent, "BH9_Quest_TaskBayWorkbench", new Vector3(0f, 0.27f, -1.42f), new Vector3(3.65f, 0.18f, 1.18f), tableMaterial);
            CreateShellPart(parent, "BH9_Quest_TaskBayWorkbench_Rim", new Vector3(0f, 0.39f, -1.42f), new Vector3(3.82f, 0.04f, 1.28f), rimMaterial);
            CreateShellPart(parent, "BH9_Quest_TaskBay_ReadyCapsule", new Vector3(-1.1f, 0.47f, -1.42f), new Vector3(0.48f, 0.16f, 0.84f), CreateMaterial("Quest Ready Capsule", green * 0.55f, green * 1.3f));
            CreateShellPart(parent, "BH9_Quest_TaskBay_ActiveCapsule", new Vector3(0f, 0.49f, -1.42f), new Vector3(0.5f, 0.18f, 0.92f), CreateMaterial("Quest Active Capsule", cyan * 0.6f, cyan * 1.45f));
            CreateShellPart(parent, "BH9_Quest_TaskBay_BlockedCapsule", new Vector3(1.1f, 0.47f, -1.42f), new Vector3(0.48f, 0.16f, 0.84f), CreateMaterial("Quest Blocked Capsule", red * 0.5f, red * 1.25f));
            CreateShellPart(parent, "BH9_Quest_TaskBay_HandoffRail", new Vector3(0f, 0.58f, -1.98f), new Vector3(2.55f, 0.045f, 0.08f), CreateMaterial("Quest Handoff Rail", amber * 0.55f, amber * 1.35f));
        }

        private static void CreateQuestTaskBayPanelCard(
            Transform parent,
            string panelId,
            string title,
            string metric,
            string status,
            string detail,
            string action,
            int index,
            Vector3 localPosition,
            Color accentColor,
            float scale = 1f)
        {
            var root = new GameObject("BH9_PanelCard_" + SanitizeName(panelId)).transform;
            root.SetParent(parent, false);
            root.localPosition = localPosition;
            root.localRotation = Quaternion.Euler(6f, 180f, 0f);
            root.localScale = Vector3.one * Mathf.Clamp(scale, 0.7f, 1.2f);

            var stateColor = index switch
            {
                1 => new Color(1f, 0.78f, 0.36f),
                2 => new Color(0.8f, 0.74f, 1f),
                3 => new Color(0.46f, 1f, 0.64f),
                _ => new Color(0.2f, 0.9f, 1f)
            };

            var backplateMaterial = CreateInteriorKitMaterial(
                "BH9 Quest Panel Backplate " + index.ToString("00"),
                PanelFull,
                Color.Lerp(new Color(0.018f, 0.024f, 0.032f), stateColor, 0.08f),
                Color.Lerp(accentColor, stateColor, 0.35f) * 0.28f,
                stateColor,
                0.1f,
                index % 2 == 0 ? KitMaterialRectangularScreenB : KitMaterialComputer01);
            var trimMaterial = CreateInteriorKitMaterial(
                "BH9 Quest Panel Trim " + index.ToString("00"),
                PanelRectangularScreen03,
                Color.Lerp(new Color(0.035f, 0.045f, 0.052f), accentColor, 0.24f),
                stateColor * 1.05f,
                stateColor,
                0.18f,
                index % 2 == 0 ? KitMaterialTargetBlue : KitMaterialTargetYellow);

            CreateShellPart(root, "BH9_PanelCard_Backplate", Vector3.zero, new Vector3(2.42f, 0.78f, 0.05f), backplateMaterial);
            CreateShellPart(root, "BH9_PanelCard_Header", new Vector3(0f, 0.28f, -0.034f), new Vector3(2.26f, 0.1f, 0.038f), trimMaterial);
            CreateShellPart(root, "BH9_PanelCard_StateLamp", new Vector3(-0.98f, 0.07f, -0.052f), new Vector3(0.1f, 0.24f, 0.038f), CreateMaterial("BH9 Quest Panel State " + index.ToString("00"), stateColor * 0.72f, stateColor * 1.55f));

            CreatePanelText(root, "BH9_PanelTitle", title, new Vector3(0f, 0.28f, -0.084f), ResolveQuestTitleSize(title), 38, Color.Lerp(Color.white, accentColor, 0.18f), TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelMetric", metric, new Vector3(0f, 0.07f, -0.084f), 0.025f, 34, stateColor, TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelStatus", status, new Vector3(0f, -0.115f, -0.084f), ResolveQuestLineSize(status), 28, new Color(0.92f, 0.98f, 1f), TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelList", detail, new Vector3(0f, -0.255f, -0.084f), ResolveQuestLineSize(detail), 26, new Color(0.78f, 0.88f, 0.93f), TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelAction", action, new Vector3(0f, -0.36f, -0.084f), ResolveQuestLineSize(action), 25, Color.Lerp(Color.white, stateColor, 0.48f), TextAnchor.MiddleCenter);
        }

        private static float ResolveQuestTitleSize(string value)
        {
            return string.IsNullOrEmpty(value) || value.Length <= 11 ? 0.029f : 0.025f;
        }

        private static float ResolveQuestLineSize(string value)
        {
            return string.IsNullOrEmpty(value) || value.Length <= 15 ? 0.019f : 0.0165f;
        }

        private static void CreateJanusBridgePanelCard(
            Transform parent,
            string panelId,
            string title,
            string metric,
            string status,
            string detail,
            string action,
            int index,
            Vector3 localPosition,
            Color accentColor,
            bool routeMap)
        {
            var root = new GameObject("BH9_PanelCard_" + SanitizeName(panelId)).transform;
            root.SetParent(parent, false);
            root.localPosition = localPosition;
            root.localRotation = Quaternion.Euler(8f, 180f, 0f);

            var stateColor = index switch
            {
                1 => new Color(0.46f, 1f, 0.64f),
                2 => new Color(0.8f, 0.74f, 1f),
                3 => new Color(1f, 0.82f, 0.38f),
                _ => new Color(0.2f, 0.9f, 1f)
            };

            var backplateMaterial = CreateInteriorKitMaterial(
                "BH9 Janus Panel Backplate " + index.ToString("00"),
                HoloWindow,
                new Color(0.01f, 0.018f, 0.03f),
                Color.Lerp(accentColor, stateColor, 0.35f) * 0.24f,
                stateColor,
                0.12f,
                routeMap ? KitMaterialStargateWarp : KitMaterialForceField01);
            var trimMaterial = CreateInteriorKitMaterial(
                "BH9 Janus Panel Trim " + index.ToString("00"),
                HoloRing,
                Color.Lerp(new Color(0.03f, 0.045f, 0.055f), accentColor, 0.3f),
                stateColor * 0.95f,
                stateColor,
                0.18f,
                routeMap ? KitMaterialStargateWarpGreen : KitMaterialHudVisor);

            CreateShellPart(root, "BH9_PanelCard_Backplate", Vector3.zero, new Vector3(2.18f, 0.82f, 0.045f), backplateMaterial);
            CreateShellPart(root, "BH9_PanelCard_Header", new Vector3(0f, 0.31f, -0.032f), new Vector3(2.06f, 0.085f, 0.036f), trimMaterial);
            CreateShellPart(root, "BH9_PanelCard_StateLamp", new Vector3(-0.94f, 0.12f, -0.048f), new Vector3(0.08f, 0.24f, 0.036f), CreateMaterial("BH9 Janus Panel State " + index.ToString("00"), stateColor * 0.75f, stateColor * 1.6f));

            if (routeMap)
            {
                CreateShellPart(root, "BH9_PanelRouteLine_Main", new Vector3(0f, -0.06f, -0.05f), new Vector3(1.42f, 0.025f, 0.024f), trimMaterial);
                CreateShellPart(root, "BH9_PanelRouteNode_Janus", new Vector3(-0.62f, -0.06f, -0.068f), new Vector3(0.12f, 0.12f, 0.03f), CreateMaterial("BH9 Janus Route Node A", stateColor * 0.8f, stateColor * 1.45f));
                CreateShellPart(root, "BH9_PanelRouteNode_Overwatch", new Vector3(0f, -0.06f, -0.068f), new Vector3(0.1f, 0.1f, 0.03f), CreateMaterial("BH9 Janus Route Node B", new Color(0.46f, 1f, 0.64f) * 0.75f, new Color(0.46f, 1f, 0.64f) * 1.35f));
                CreateShellPart(root, "BH9_PanelRouteNode_Quest", new Vector3(0.62f, -0.06f, -0.068f), new Vector3(0.1f, 0.1f, 0.03f), CreateMaterial("BH9 Janus Route Node C", new Color(1f, 0.82f, 0.38f) * 0.75f, new Color(1f, 0.82f, 0.38f) * 1.35f));
            }

            CreatePanelText(root, "BH9_PanelTitle", title, new Vector3(0f, 0.31f, -0.074f), 0.027f, 34, Color.Lerp(Color.white, accentColor, 0.18f), TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelMetric", metric, new Vector3(0f, 0.12f, -0.074f), 0.022f, 30, stateColor, TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelStatus", status, new Vector3(0f, -0.1f, -0.074f), 0.018f, 26, new Color(0.9f, 0.98f, 1f), TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelList", detail, new Vector3(0f, -0.255f, -0.074f), 0.016f, 24, new Color(0.74f, 0.86f, 0.92f), TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelAction", action, new Vector3(0f, -0.37f, -0.074f), 0.015f, 23, Color.Lerp(Color.white, stateColor, 0.5f), TextAnchor.MiddleCenter);
        }

        private static void CreateInteriorPanelCard(Transform parent, FleetNode node, string panelId, int index, Vector3 localPosition, Color accentColor)
        {
            var state = ResolvePanelState(node, index);
            var root = new GameObject("BH9_PanelCard_" + SanitizeName(panelId)).transform;
            root.SetParent(parent, false);
            root.localPosition = localPosition;
            root.localRotation = Quaternion.Euler(10f, 180f, 0f);

            var backplateMaterial = CreateInteriorKitMaterial(
                "BH9 Panel Backplate " + index.ToString("00"),
                PanelFull,
                new Color(0.012f, 0.02f, 0.032f),
                Color.Lerp(accentColor, state.color, 0.35f) * 0.18f,
                state.color,
                0.1f,
                index % 2 == 0 ? KitMaterialRectangularScreenA : KitMaterialComputer03);
            var trimMaterial = CreateInteriorKitMaterial(
                "BH9 Panel Trim " + index.ToString("00"),
                ScreenAngle,
                Color.Lerp(new Color(0.035f, 0.048f, 0.06f), accentColor, 0.25f),
                state.color * 0.9f,
                state.color,
                0.18f,
                index % 2 == 0 ? KitMaterialTargetBlue : KitMaterialCircularScreenA);

            CreateShellPart(root, "BH9_PanelCard_Backplate", Vector3.zero, new Vector3(1.42f, 0.92f, 0.045f), backplateMaterial);
            CreateShellPart(root, "BH9_PanelCard_Header", new Vector3(0f, 0.37f, -0.032f), new Vector3(1.34f, 0.09f, 0.036f), trimMaterial);
            CreateShellPart(root, "BH9_PanelCard_StateLamp", new Vector3(-0.6f, 0.2f, -0.048f), new Vector3(0.07f, 0.14f, 0.036f), CreateMaterial("BH9 Panel State " + state.label, state.color * 0.75f, state.color * 1.6f));

            CreatePanelText(root, "BH9_PanelTitle", FormatPanelLabel(panelId), new Vector3(0f, 0.37f, -0.074f), 0.022f, 30, Color.Lerp(Color.white, accentColor, 0.22f), TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelMetric", ResolvePanelMetric(node, index), new Vector3(0f, 0.16f, -0.074f), 0.019f, 28, state.color, TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelStatus", state.label, new Vector3(-0.27f, -0.07f, -0.074f), 0.0155f, 24, state.color, TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelList", ResolvePanelListLine(node, index), new Vector3(0.22f, -0.07f, -0.074f), 0.0145f, 23, new Color(0.9f, 0.98f, 1f), TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelProvenance", ResolvePanelProvenance(node), new Vector3(0f, -0.28f, -0.074f), 0.0125f, 20, new Color(0.72f, 0.84f, 0.9f), TextAnchor.MiddleCenter);
            CreatePanelText(root, "BH9_PanelAction", ResolvePanelAction(index), new Vector3(0f, -0.405f, -0.074f), 0.0125f, 20, Color.Lerp(Color.white, accentColor, 0.5f), TextAnchor.MiddleCenter);
        }

        private static (string label, Color color) ResolvePanelState(FleetNode node, int index)
        {
            var status = (node?.status ?? string.Empty).ToLowerInvariant();
            if (status.Contains("missing") || status.Contains("blocked") || status.Contains("unavailable"))
            {
                return ("UNAVAILABLE", new Color(1f, 0.52f, 0.28f));
            }

            if (index == 2)
            {
                return ("CACHED", new Color(0.8f, 0.74f, 1f));
            }

            if (index == 3)
            {
                return ("READY", new Color(0.46f, 1f, 0.64f));
            }

            return ("LIVE", new Color(0.2f, 0.9f, 1f));
        }

        private static void CreatePanelText(Transform parent, string name, string textValue, Vector3 localPosition, float characterSize, int fontSize, Color color, TextAnchor anchor)
        {
            var label = new GameObject(name);
            label.transform.SetParent(parent, false);
            label.transform.localPosition = localPosition;

            var text = label.AddComponent<TextMesh>();
            text.text = textValue;
            text.anchor = anchor;
            text.alignment = TextAlignment.Center;
            text.fontSize = fontSize;
            text.characterSize = characterSize;
            text.color = color;
        }

        private static string ResolvePanelMetric(FleetNode node, int index)
        {
            var stats = node?.stats;
            var value = index switch
            {
                0 => stats?.energy ?? 0,
                1 => stats?.sensors ?? 0,
                2 => stats?.crewCapacity ?? 0,
                _ => stats?.complexity ?? 0
            };

            var label = index switch
            {
                0 => "ENERGY",
                1 => "SIGNAL",
                2 => "CREW",
                _ => "LOAD"
            };

            return label + " " + Mathf.Clamp(value, 0, 999).ToString("000");
        }

        private static string ResolvePanelListLine(FleetNode node, int index)
        {
            var actions = node?.phoneActions;
            if (actions != null && actions.Length > 0)
            {
                return CompactPanelText(actions[Mathf.Abs(index) % actions.Length], 16);
            }

            var rooms = node?.rooms;
            if (rooms != null && rooms.Length > 0)
            {
                return CompactPanelText(rooms[Mathf.Abs(index) % rooms.Length], 16);
            }

            return "NO SOURCE";
        }

        private static string ResolvePanelProvenance(FleetNode node)
        {
            var truth = string.IsNullOrWhiteSpace(node?.truthStatus) ? "runtime" : node.truthStatus;
            return CompactPanelText("SRC " + truth, 18);
        }

        private static string ResolvePanelAction(int index)
        {
            return index % 2 == 0 ? "PHONE + DESKTOP" : "OPEN PANEL";
        }

        private static string CompactPanelText(string value, int maxLength)
        {
            var safeValue = string.IsNullOrWhiteSpace(value) ? "n/a" : value.Trim().Replace('-', ' ');
            safeValue = safeValue.ToUpperInvariant();
            return safeValue.Length <= maxLength ? safeValue : safeValue.Substring(0, maxLength - 1) + ".";
        }

        private static string FormatPanelLabel(string panelId)
        {
            if (string.IsNullOrWhiteSpace(panelId))
            {
                return "Panel";
            }

            var label = panelId.Replace('-', ' ').Replace('_', ' ');
            return label.Length <= 18 ? label.ToUpperInvariant() : label.Substring(0, 18).ToUpperInvariant();
        }

        private static string ResolveExteriorPath(FleetNode node, string shipClass)
        {
            var nodeId = (node?.id ?? string.Empty).ToLowerInvariant();
            if (nodeId == "hapa-spaceship-desktop-hijack")
            {
                return InfinityFlyMode;
            }

            if (nodeId == "hapa-overwatch-kanban")
            {
                return Aquila;
            }

            if (nodeId == "hapa-open-tasks-node")
            {
                return Constellation;
            }

            if (nodeId == "hapa-lore-node")
            {
                return KitStationCorePtolemy;
            }

            if (nodeId == "hapa-avatar-node")
            {
                return Falabella;
            }

            if (nodeId == "hapa-aholo-viewer")
            {
                return Walkyrie;
            }

            if (nodeId == "hapa-media-node")
            {
                return Lullaby;
            }

            if (nodeId == "hapa-mlx-station")
            {
                return Isabella;
            }

            if (nodeId == "hapa-luminastem-station")
            {
                return Ptolemy;
            }

            if (nodeId == "hapa-dev-proto")
            {
                return Akorn;
            }

            if (nodeId == "hapa-telemetry-node")
            {
                return Akorn;
            }

            if (nodeId == "hapa-anvil-node")
            {
                return Akorn;
            }

            var normalized = ((node?.nodeType ?? string.Empty) + " " + (shipClass ?? string.Empty) + " " + (node?.visual?.prefabHint ?? string.Empty)).ToLowerInvariant();

            if (normalized.Contains("command") || normalized.Contains("carrier") || normalized.Contains("dev-proto"))
            {
                return Aquila;
            }

            if (normalized.Contains("telemetry") || normalized.Contains("sensor") || normalized.Contains("lance"))
            {
                return Walkyrie;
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

        private static int ResolveExteriorRendererBudget(FleetNode node)
        {
            var nodeId = (node?.id ?? string.Empty).ToLowerInvariant();
            if (nodeId.Contains("luminastem"))
            {
                return 120;
            }

            if (nodeId.Contains("lore"))
            {
                return 72;
            }

            if (nodeId.Contains("avatar"))
            {
                return 108;
            }

            if (nodeId.Contains("janus") || nodeId.Contains("spaceship-desktop-hijack"))
            {
                return 128;
            }

            if (nodeId.Contains("media"))
            {
                return 96;
            }

            return 80;
        }

        private static bool IsJanusGatewayNode(FleetNode node)
        {
            var nodeId = node?.id ?? string.Empty;
            return nodeId.Equals("hapa-spaceship-desktop-hijack", StringComparison.OrdinalIgnoreCase) ||
                   nodeId.IndexOf("janus", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsOverwatchNode(FleetNode node)
        {
            var nodeId = node?.id ?? string.Empty;
            return nodeId.Equals("hapa-overwatch-kanban", StringComparison.OrdinalIgnoreCase) ||
                   nodeId.IndexOf("overwatch", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsQuestNode(FleetNode node)
        {
            var nodeId = node?.id ?? string.Empty;
            return nodeId.Equals("hapa-open-tasks-node", StringComparison.OrdinalIgnoreCase) ||
                   nodeId.IndexOf("open-tasks", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsAvatarNode(FleetNode node)
        {
            var nodeId = node?.id ?? string.Empty;
            return nodeId.Equals("hapa-avatar-node", StringComparison.OrdinalIgnoreCase) ||
                   nodeId.IndexOf("avatar", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsAholoNode(FleetNode node)
        {
            var nodeId = node?.id ?? string.Empty;
            return nodeId.Equals("hapa-aholo-viewer", StringComparison.OrdinalIgnoreCase) ||
                   nodeId.IndexOf("aholo", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsMediaNode(FleetNode node)
        {
            var nodeId = node?.id ?? string.Empty;
            return nodeId.Equals("hapa-media-node", StringComparison.OrdinalIgnoreCase) ||
                   nodeId.IndexOf("media", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static int ResolveInteriorRendererBudget(FleetNode node, string roomName, int index)
        {
            var normalized = ((node?.id ?? string.Empty) + " " + (roomName ?? string.Empty)).ToLowerInvariant();
            if (index == 0)
            {
                return normalized.Contains("lore") || normalized.Contains("archive") ? 64 : 52;
            }

            if (normalized.Contains("reactor") || normalized.Contains("core") || normalized.Contains("archive"))
            {
                return 44;
            }

            return 36;
        }

        private static string ResolveRoomPrefab(FleetNode node, string roomName, int index)
        {
            var nodeId = (node?.id ?? string.Empty).ToLowerInvariant();
            if (nodeId.Contains("luminastem") || nodeId.Contains("lore"))
            {
                return StationRoom;
            }

            if (nodeId.Contains("janus") || nodeId.Contains("overwatch"))
            {
                return CommandCenter;
            }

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
                1 => InteriorModule01B,
                2 => InteriorModule02B,
                _ => InteriorModule03B
            };
        }

        private static string ResolveRoomProp(FleetNode node, string roomName)
        {
            var nodeId = (node?.id ?? string.Empty).ToLowerInvariant();
            if (nodeId.Contains("aholo"))
            {
                return HoloTable;
            }

            if (nodeId.Contains("mlx"))
            {
                return Reactor;
            }

            if (nodeId.Contains("avatar"))
            {
                return CryoPod;
            }

            if (nodeId.Contains("overwatch") || nodeId.Contains("lore") || nodeId.Contains("media"))
            {
                return Screen;
            }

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
            var nodeId = (node?.id ?? string.Empty).ToLowerInvariant();
            if (nodeId == "hapa-dev-proto")
            {
                return 7.8f;
            }

            if (nodeId == "hapa-telemetry-node")
            {
                return 7.2f;
            }

            if (nodeId == "hapa-anvil-node")
            {
                return 7.6f;
            }

            if (nodeId == "hapa-spaceship-desktop-hijack")
            {
                return 8.2f;
            }

            if (nodeId == "hapa-overwatch-kanban")
            {
                return 7.4f;
            }

            if (nodeId == "hapa-luminastem-station")
            {
                return 10.5f;
            }

            if (nodeId == "hapa-avatar-node")
            {
                return 8.1f;
            }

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

            var foundRenderer = false;
            var bounds = new Bounds(root.position, Vector3.one);
            var foundFallbackRenderer = false;
            var fallbackBounds = new Bounds(root.position, Vector3.one);
            for (var i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null || !renderers[i].enabled || !renderers[i].gameObject.activeInHierarchy)
                {
                    continue;
                }

                var rendererBounds = renderers[i].bounds;
                if (!foundFallbackRenderer)
                {
                    fallbackBounds = rendererBounds;
                    foundFallbackRenderer = true;
                }
                else
                {
                    fallbackBounds.Encapsulate(rendererBounds);
                }

                var largestAxis = Mathf.Max(rendererBounds.size.x, Mathf.Max(rendererBounds.size.y, rendererBounds.size.z));
                if (largestAxis > RuntimeRendererOutlierAxisLimit)
                {
                    continue;
                }

                if (!foundRenderer)
                {
                    bounds = rendererBounds;
                    foundRenderer = true;
                    continue;
                }

                bounds.Encapsulate(rendererBounds);
            }

            if (!foundRenderer)
            {
                return foundFallbackRenderer ? fallbackBounds : new Bounds(root.position, Vector3.one);
            }

            return bounds;
        }

        private static GameObject LoadPrefab(string path)
        {
            var runtimePrefab = HapaShipKitRuntimeLibrary.LoadPrefab(path);
            if (runtimePrefab != null)
            {
                return runtimePrefab;
            }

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
            foreach (var text in instance.GetComponentsInChildren<TextMesh>(true))
            {
                if (text != null)
                {
                    text.gameObject.SetActive(false);
                }
            }

            foreach (var line in instance.GetComponentsInChildren<LineRenderer>(true))
            {
                if (line != null)
                {
                    line.enabled = false;
                }
            }

            foreach (var particleRenderer in instance.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                if (particleRenderer != null)
                {
                    particleRenderer.enabled = false;
                }
            }

            foreach (var particle in instance.GetComponentsInChildren<ParticleSystem>(true))
            {
                if (particle != null)
                {
                    particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }
            }

            foreach (var behaviour in instance.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (behaviour == null)
                {
                    continue;
                }

                behaviour.enabled = false;
            }

            foreach (var animator in instance.GetComponentsInChildren<Animator>(true))
            {
                if (animator != null)
                {
                    animator.enabled = false;
                }
            }

            foreach (var animation in instance.GetComponentsInChildren<Animation>(true))
            {
                if (animation != null)
                {
                    animation.enabled = false;
                }
            }

            foreach (var collider in instance.GetComponentsInChildren<Collider>(true))
            {
                if (collider != null)
                {
                    collider.enabled = false;
                }
            }

            foreach (var rigidbody in instance.GetComponentsInChildren<Rigidbody>(true))
            {
                if (rigidbody == null)
                {
                    continue;
                }

                rigidbody.isKinematic = true;
                rigidbody.detectCollisions = false;
                rigidbody.Sleep();
            }

            foreach (var camera in instance.GetComponentsInChildren<Camera>(true))
            {
                camera.enabled = false;
            }

            foreach (var light in instance.GetComponentsInChildren<Light>(true))
            {
                if (light == null)
                {
                    continue;
                }

                light.shadows = LightShadows.None;
                light.enabled = false;
            }

            foreach (var listener in instance.GetComponentsInChildren<AudioListener>(true))
            {
                listener.enabled = false;
            }
        }

        private static void SetRenderersEnabled(GameObject instance, bool enabled)
        {
            if (instance == null)
            {
                return;
            }

            var renderers = instance.GetComponentsInChildren<Renderer>(true);
            for (var i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].enabled = enabled;
                }
            }
        }

        private static RendererTrimResult LimitRendererComplexity(GameObject instance, int maxEnabledRenderers)
        {
            if (instance == null)
            {
                return new RendererTrimResult(0, 0);
            }

            var renderers = instance.GetComponentsInChildren<Renderer>(true);
            var enabledRenderers = new List<Renderer>(renderers.Length);
            for (var i = 0; i < renderers.Length; i++)
            {
                var renderer = renderers[i];
                if (renderer == null || !renderer.enabled || renderer is ParticleSystemRenderer || renderer is LineRenderer)
                {
                    continue;
                }

                enabledRenderers.Add(renderer);
            }

            var total = enabledRenderers.Count;
            var budget = Mathf.Clamp(maxEnabledRenderers, 8, Mathf.Max(8, total));
            if (total <= budget)
            {
                return new RendererTrimResult(total, total);
            }

            enabledRenderers.Sort((left, right) => EstimateRendererImportance(right).CompareTo(EstimateRendererImportance(left)));
            for (var i = budget; i < enabledRenderers.Count; i++)
            {
                if (enabledRenderers[i] != null)
                {
                    enabledRenderers[i].enabled = false;
                }
            }

            return new RendererTrimResult(total, budget);
        }

        private static float EstimateRendererImportance(Renderer renderer)
        {
            if (renderer == null)
            {
                return 0f;
            }

            var size = renderer.bounds.size;
            var importance = size.sqrMagnitude;
            if (renderer.sharedMaterial != null && renderer.sharedMaterial.IsKeywordEnabled("_EMISSION"))
            {
                importance += 0.25f;
            }

            return importance;
        }

        private static void DisableCollider(GameObject target)
        {
            var collider = target.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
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

        private readonly struct RendererTrimResult
        {
            public RendererTrimResult(int total, int kept)
            {
                this.total = total;
                this.kept = kept;
            }

            public readonly int total;
            public readonly int kept;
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
