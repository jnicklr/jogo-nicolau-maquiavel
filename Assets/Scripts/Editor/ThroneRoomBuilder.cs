using System.IO;
using TMPro;
using TMPro.EditorUtilities;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ThePrince.Cameras;
using ThePrince.Core;
using ThePrince.Decisions;
using ThePrince.Dialogue;
using ThePrince.Events;
using ThePrince.Interaction;
using ThePrince.Kingdom;
using ThePrince.NPC;
using ThePrince.Player;
using ThePrince.UI;

namespace ThePrince.EditorTools
{
    /// <summary>
    /// Constrói a cena completa com um clique (Tools > Build Throne Room):
    /// castelo (sala do trono + corredor + quarto + sala de planejamento) com
    /// colisão invisível, jogador em primeira pessoa, NPCs de audiência,
    /// câmera, Canvas UI e o banco de dados da campanha (CampaignDatabaseBuilder).
    /// Idempotente: rodar de novo recria a cena e atualiza os assets sem duplicar.
    /// </summary>
    public static class ThroneRoomBuilder
    {
        private const string ScenePath = "Assets/Scenes/ThroneRoom.unity";
        private const string MessengerMaterialPath = "Assets/Art/Materials/Messenger.mat";
        private const string StoneMaterialPath = "Assets/Art/Materials/StoneDais.mat";
        private const string WoodMaterialPath = "Assets/Art/Materials/WoodDark.mat";
        private const string ParchmentMaterialPath = "Assets/Art/Materials/Parchment.mat";
        private const string GoldMaterialPath = "Assets/Art/Materials/GoldTrim.mat";
        private const string RoyalBlueMaterialPath = "Assets/Art/Materials/RoyalBlue.mat";
        private const string ForestGreenMaterialPath = "Assets/Art/Materials/ForestGreen.mat";

        // Identidade visual por sala (estandartes e luz)
        private static readonly Color RoyalBlue = new Color(0.137f, 0.188f, 0.306f);   // #23304E (quarto)
        private static readonly Color ForestGreen = new Color(0.180f, 0.290f, 0.173f); // #2E4A2C (planejamento)

        private const string PrefabRoot = "Assets/Modular Castle/Assets/prefabs/";
        private const string FloorPrefab = PrefabRoot + "floor1.prefab";
        private const string FloorAltPrefab = PrefabRoot + "floor2.prefab";
        private const string WallPrefab = PrefabRoot + "wall1.prefab";
        private const string DoorwayPrefab = PrefabRoot + "doorway1.prefab";
        private const string PillarPrefab = PrefabRoot + "pillar1.prefab";
        private const string CarpetPrefab = PrefabRoot + "carpet1.prefab";
        private const string Carpet2Prefab = PrefabRoot + "carpet2.prefab";
        private const string CarpetAltPrefab = PrefabRoot + "carpet3.prefab";
        private const string TorchPrefab = PrefabRoot + "torch.prefab";
        private const string GuardPrefab = PrefabRoot + "mannequin_armor.prefab";
        private const string BarrelPrefab = PrefabRoot + "barrel.prefab";
        private const string CandleholderPrefab = PrefabRoot + "candleholder1.prefab";
        private const string BedPrefab = PrefabRoot + "bed1.prefab";
        private const string BoxPrefab = PrefabRoot + "box1.prefab";
        private const string ChestPrefab = PrefabRoot + "box2.prefab";
        private const string PillowPrefab = PrefabRoot + "pillow.prefab";
        private const string CandlePrefab = PrefabRoot + "candle1.prefab";
        private const string CandleAltPrefab = PrefabRoot + "candle2.prefab";
        private const string WeaponStandPrefab = PrefabRoot + "stand with weapons.prefab";
        private const string ThroneModelPath = "Assets/Objects/source/Throne.fbx";
        private const string ThroneMatLambert3 = "Assets/Objects/Materials/Throne_lambert3_BaseColor.tga.mat";
        private const string ThroneMatLambert4 = "Assets/Objects/Materials/Throne_lambert4_BaseColor.tga.mat";

        private enum WallSide
        {
            North,
            South,
            East,
            West
        }

        private class BuildContext
        {
            public float TileX;
            public float TileZ;
            public float ThroneHalfW;
            public float ThroneHalfD;
            public float DaisTopY;
            public float DaisCenterZ;
            public Vector3 BedroomCenter;
            public Vector3 PlanningCenter;
            public Transform MainDoorSpawn;
            public Transform MidPoint;
            public Transform StopPoint;
            public Transform ThroneFocus;
            public Transform Day1PlayerSpawn;
            public Transform BedroomSpawn;
            public Transform ThroneWakeSpawn;
            public Transform ActorsRoot;
            public BedInteractable Bed;
            public PlanningBoardInteractable Board;
            public PlayerController Player;
            public PlayerInteractor Interactor;
            public Transform PlayerHead;
            public Camera Camera;
            public Transform WideAnchor;
            public Transform FrontAnchor;
            public Transform IntroDollyStart;
            public Transform IntroDollyEnd;
            public Transform MenuViewAnchor;
        }

        private class UiRefs
        {
            public DialoguePanelUI DialoguePanel;
            public ChoicePanelUI ChoicePanel;
            public VariablesPanelUI VariablesPanel;
            public NotificationUI Notification;
            public ConsequenceUI Consequence;
            public InteractionPromptUI Prompt;
            public CrosshairUI Crosshair;
            public DayBannerUI Banner;
            public DaySummaryUI Summary;
            public EndingUI Ending;
            public KingdomStatusButtonUI StatusButton;
            public MainMenuUI MainMenu;
            public CreditsUI Credits;
            public ScreenFaderUI ScreenFader;
        }

        [MenuItem("Tools/Build Throne Room")]
        public static void Build()
        {
            if (!EnsureTmpEssentials())
            {
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            EnsureFolders();
            CampaignDefinitionSO campaign = CampaignDatabaseBuilder.BuildDatabase();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            SetupLighting();
            BuildContext context = BuildCastle();
            BuildPlayer(context);
            BuildCameras(context);
            UiRefs ui = BuildUserInterface();
            WireSystems(context, ui, campaign);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings();
            AssetDatabase.SaveAssets();

            Debug.Log("[ThroneRoomBuilder] Cena construída e salva em " + ScenePath);
            EditorUtility.DisplayDialog("Build Throne Room",
                "Castelo construído com sucesso!\n\n" +
                "- Cena: " + ScenePath + "\n" +
                "- Campanha: Assets/Data/Campaign.asset (3 dias, 16 eventos, 10 finais)\n" +
                "- Retratos: Assets/Art/Portraits (placeholders substituíveis)\n\n" +
                "Aperte Play: o jogo abre no menu medieval — JOGAR inicia a intro de frente " +
                "para o trono. WASD + mouse, E para interagir, M para o painel do principado. " +
                "Ao fim da campanha: final → créditos → menu.",
                "OK");
        }

        // ------------------------------------------------------------------
        // Pré-requisitos
        // ------------------------------------------------------------------

        private static bool EnsureTmpEssentials()
        {
            const string settingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
            if (File.Exists(settingsPath))
            {
                return true;
            }

            string packagePath = Path.Combine(TMP_EditorUtility.packageFullPath, "Package Resources/TMP Essential Resources.unitypackage");
            if (!File.Exists(packagePath))
            {
                EditorUtility.DisplayDialog("Build Throne Room",
                    "Não foi possível localizar os TMP Essential Resources.\n" +
                    "Importe manualmente via Window > TextMeshPro > Import TMP Essential Resources " +
                    "e execute Tools > Build Throne Room novamente.", "OK");
                return false;
            }

            AssetDatabase.ImportPackage(packagePath, false);
            AssetDatabase.Refresh();

            if (File.Exists(settingsPath))
            {
                return true;
            }

            EditorUtility.DisplayDialog("Build Throne Room",
                "Os TMP Essential Resources foram importados agora.\n" +
                "Execute Tools > Build Throne Room novamente para concluir a construção da cena.", "OK");
            return false;
        }

        private static void EnsureFolders()
        {
            BuilderUtils.EnsureFolder("Assets/Scenes");
            BuilderUtils.EnsureFolder("Assets/Art/Materials");
            BuilderUtils.EnsureFolder("Assets/Prefabs/Characters");
            BuilderUtils.EnsureFolder("Assets/Prefabs/UI");
            BuilderUtils.EnsureFolder("Assets/Prefabs/Environment");
            BuilderUtils.EnsureFolder("Assets/Audio");
            BuilderUtils.EnsureFolder("Assets/Animations");
        }

        // ------------------------------------------------------------------
        // Iluminação
        // ------------------------------------------------------------------

        private static void SetupLighting()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.25f, 0.23f, 0.26f);
            RenderSettings.fog = false;

            var sunGo = new GameObject("Directional Light", typeof(Light));
            Light sun = sunGo.GetComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 0.45f;
            sun.color = new Color(0.80f, 0.83f, 0.92f);
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(55f, -25f, 0f);
        }

        // ------------------------------------------------------------------
        // Castelo: cascas das salas
        // ------------------------------------------------------------------

        private static BuildContext BuildCastle()
        {
            var context = new BuildContext();
            Transform envRoot = new GameObject("Environment").transform;
            context.ActorsRoot = new GameObject("Actors").transform;

            Bounds floorBounds = BuilderUtils.ProbeBounds(FloorPrefab);
            float tileX = Mathf.Max(0.5f, floorBounds.size.x);
            float tileZ = Mathf.Max(0.5f, floorBounds.size.z);
            context.TileX = tileX;
            context.TileZ = tileZ;

            int throneTilesX = Mathf.Clamp(Mathf.RoundToInt(22f / tileX), 3, 12);
            int throneTilesZ = Mathf.Clamp(Mathf.RoundToInt(30f / tileZ), 4, 16);
            context.ThroneHalfW = throneTilesX * tileX * 0.5f;
            context.ThroneHalfD = throneTilesZ * tileZ * 0.5f;

            Bounds doorBounds = BuilderUtils.ProbeBounds(DoorwayPrefab);
            float doorWidth = Mathf.Clamp(Mathf.Max(doorBounds.size.x, doorBounds.size.z), 1.8f, 4f);

            // Sala do trono: porta principal ao sul, porta para o corredor a leste.
            Transform throneRoot = BuildRoomShell("ThroneRoom", Vector3.zero, throneTilesX, throneTilesZ,
                new[] { WallSide.South, WallSide.East }, new WallSide[0], tileX, tileZ, doorWidth, envRoot);

            // Anexo a leste: corredor + quarto (norte) + sala de planejamento (sul).
            // Os anexos "pulam" as paredes coincidentes (a parede leste do salão e as
            // paredes do corredor servem de parede para os vizinhos — sem geometria duplicada).
            float annexCenterX = context.ThroneHalfW + 1.5f * tileX;
            var corridorCenter = new Vector3(annexCenterX, 0f, 0f);
            context.BedroomCenter = new Vector3(annexCenterX, 0f, 2f * tileZ);
            context.PlanningCenter = new Vector3(annexCenterX, 0f, -2f * tileZ);

            Transform corridorRoot = BuildRoomShell("Corridor", corridorCenter, 3, 1,
                new[] { WallSide.North, WallSide.South }, new[] { WallSide.West }, tileX, tileZ, doorWidth, envRoot);

            Transform bedroomRoot = BuildRoomShell("Bedroom", context.BedroomCenter, 3, 3,
                new WallSide[0], new[] { WallSide.South, WallSide.West }, tileX, tileZ, doorWidth, envRoot);

            Transform planningRoot = BuildRoomShell("PlanningRoom", context.PlanningCenter, 3, 3,
                new WallSide[0], new[] { WallSide.North, WallSide.West }, tileX, tileZ, doorWidth, envRoot);

            BuildThroneRoomInterior(context, throneRoot, envRoot);
            BuildCorridorInterior(context, corridorCenter, corridorRoot);
            BuildBedroomInterior(context, bedroomRoot);
            BuildPlanningRoomInterior(context, planningRoot);

            // Marcadores de fluxo
            Transform markersRoot = new GameObject("Markers").transform;
            context.MainDoorSpawn = BuilderUtils.CreateMarker("MainDoorSpawn", new Vector3(0f, 0f, -context.ThroneHalfD + 1.2f), 0f, markersRoot);
            context.MidPoint = BuilderUtils.CreateMarker("MidPoint", new Vector3(0f, 0f, -context.ThroneHalfD * 0.2f), 0f, markersRoot);
            context.StopPoint = BuilderUtils.CreateMarker("MessengerStopPoint", new Vector3(0f, 0f, context.DaisCenterZ - 4.0f), 0f, markersRoot);
            context.Day1PlayerSpawn = BuilderUtils.CreateMarker("Day1PlayerSpawn", new Vector3(4.4f, 0f, context.DaisCenterZ - 2.0f), 180f, markersRoot);
            context.BedroomSpawn = BuilderUtils.CreateMarker("BedroomSpawn", new Vector3(context.BedroomCenter.x, 0f, context.BedroomCenter.z - 1.0f), 180f, markersRoot);
            // Acordar: de frente para o trono, fora do eixo dos NPCs (que andam por x = 0).
            context.ThroneWakeSpawn = BuilderUtils.CreateMarker("ThroneWakeSpawn", new Vector3(1.7f, 0f, context.DaisCenterZ - 5.5f), -12f, markersRoot);

            return context;
        }

        private static Transform BuildRoomShell(string name, Vector3 center, int tilesX, int tilesZ,
            WallSide[] doorSides, WallSide[] skipSides, float tileX, float tileZ, float doorWidth, Transform envRoot)
        {
            Transform roomRoot = BuilderUtils.NewChild(name, envRoot);
            float width = tilesX * tileX;
            float depth = tilesZ * tileZ;

            Transform floorRoot = BuilderUtils.NewChild("Floor", roomRoot);
            for (int i = 0; i < tilesX; i++)
            {
                for (int j = 0; j < tilesZ; j++)
                {
                    string path = (i + j) % 5 == 0 ? FloorAltPrefab : FloorPrefab;
                    float centerX = center.x + (i - (tilesX - 1) * 0.5f) * tileX;
                    float centerZ = center.z + (j - (tilesZ - 1) * 0.5f) * tileZ;
                    BuilderUtils.PlaceTopAt(path, new Vector3(centerX, 0f, centerZ), 0f, 0f, floorRoot);
                }
            }

            BuilderUtils.CreateFloorCollider(center, width, depth, roomRoot);

            Transform wallsRoot = BuilderUtils.NewChild("Walls", roomRoot);
            float halfW = width * 0.5f;
            float halfD = depth * 0.5f;

            foreach (WallSide side in new[] { WallSide.North, WallSide.South, WallSide.East, WallSide.West })
            {
                if (Contains(skipSides, side))
                {
                    continue;
                }

                GetSideLine(center, halfW, halfD, side, out Vector3 start, out Vector3 end, out bool flip, out bool alongX);

                if (Contains(doorSides, side))
                {
                    Vector3 mid = (start + end) * 0.5f;
                    Vector3 direction = (end - start).normalized;
                    float halfGap = Mathf.Min(doorWidth, (end - start).magnitude * 0.6f) * 0.5f;
                    BuilderUtils.BuildWallRun(WallPrefab, start, mid - direction * halfGap, flip, wallsRoot, true);
                    BuilderUtils.BuildWallRun(WallPrefab, mid + direction * halfGap, end, flip, wallsRoot, true);
                    BuilderUtils.PlaceOriented(DoorwayPrefab, mid, 0f, alongX, flip, wallsRoot);
                }
                else
                {
                    BuilderUtils.BuildWallRun(WallPrefab, start, end, flip, wallsRoot, true);
                }
            }

            return roomRoot;
        }

        private static void GetSideLine(Vector3 center, float halfW, float halfD, WallSide side,
            out Vector3 start, out Vector3 end, out bool flip, out bool alongX)
        {
            switch (side)
            {
                case WallSide.North:
                    start = new Vector3(center.x - halfW, 0f, center.z + halfD);
                    end = new Vector3(center.x + halfW, 0f, center.z + halfD);
                    flip = false;
                    alongX = true;
                    break;
                case WallSide.South:
                    start = new Vector3(center.x - halfW, 0f, center.z - halfD);
                    end = new Vector3(center.x + halfW, 0f, center.z - halfD);
                    flip = true;
                    alongX = true;
                    break;
                case WallSide.East:
                    start = new Vector3(center.x + halfW, 0f, center.z - halfD);
                    end = new Vector3(center.x + halfW, 0f, center.z + halfD);
                    flip = false;
                    alongX = false;
                    break;
                default:
                    start = new Vector3(center.x - halfW, 0f, center.z - halfD);
                    end = new Vector3(center.x - halfW, 0f, center.z + halfD);
                    flip = true;
                    alongX = false;
                    break;
            }
        }

        private static bool Contains(WallSide[] sides, WallSide side)
        {
            if (sides == null)
            {
                return false;
            }

            foreach (WallSide candidate in sides)
            {
                if (candidate == side)
                {
                    return true;
                }
            }

            return false;
        }

        // ------------------------------------------------------------------
        // Heráldica e identidade visual das salas
        // ------------------------------------------------------------------

        /// <summary>
        /// Estandarte de tecido pendurado: haste, pano na cor da sala, barra
        /// dourada e brasão em losango. clothTopCenter é o centro do topo do pano;
        /// yaw orienta a face do pano (0 = pano no plano XY, visível de ±Z).
        /// </summary>
        private static void BuildBanner(string name, Vector3 clothTopCenter, float yaw,
            Material cloth, Material gold, Material wood, float width, float drop, Transform parent)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, true);
            root.transform.SetPositionAndRotation(clothTopCenter, Quaternion.Euler(0f, yaw, 0f));

            BannerPart(root.transform, "Pole", new Vector3(0f, 0.05f, 0f), new Vector3(width + 0.3f, 0.06f, 0.06f), wood);
            BannerPart(root.transform, "Cloth", new Vector3(0f, -drop * 0.5f, 0f), new Vector3(width, drop, 0.04f), cloth);
            BannerPart(root.transform, "GoldBar", new Vector3(0f, -drop - 0.04f, 0f), new Vector3(width, 0.09f, 0.05f), gold);
            BannerPart(root.transform, "Emblem", new Vector3(0f, -drop * 0.45f, 0.035f), new Vector3(width * 0.32f, width * 0.32f, 0.05f), gold, 45f);
        }

        private static void BannerPart(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material material, float zRot = 0f)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = localPos;
            box.transform.localScale = localScale;
            box.transform.localRotation = Quaternion.Euler(0f, 0f, zRot);
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            // Decoração não participa de raycast/colisão.
            Object.DestroyImmediate(box.GetComponent<Collider>());
        }

        /// <summary>Placa 3D dourada (TextMeshPro world-space) sobre portas. Legível do lado -forward.</summary>
        private static void BuildSign(string text, Vector3 position, float yaw, Transform parent)
        {
            var go = new GameObject("Sign_" + text);
            go.transform.SetParent(parent, true);
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));

            var tmp = go.AddComponent<TextMeshPro>();
            tmp.text = text;
            tmp.fontSize = 5f;
            tmp.color = BuilderUtils.Gold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontStyle = FontStyles.Bold;
            tmp.rectTransform.sizeDelta = new Vector2(7f, 1f);
        }

        // ------------------------------------------------------------------
        // Interiores
        // ------------------------------------------------------------------

        private static void BuildThroneRoomInterior(BuildContext context, Transform throneRoot, Transform envRoot)
        {
            float halfW = context.ThroneHalfW;
            float halfD = context.ThroneHalfD;
            float roomDepth = halfD * 2f;

            // Pilares internos (nenhum em z = 0: a porta leste para o corredor fica lá)
            Transform pillarsRoot = BuilderUtils.NewChild("Pillars", throneRoot);
            float pillarX = halfW - 1.8f;
            float[] pillarZs = { -roomDepth * 0.4f, -roomDepth * 0.2f, roomDepth * 0.2f, roomDepth * 0.4f };
            foreach (float z in pillarZs)
            {
                BuilderUtils.PlaceGrounded(PillarPrefab, new Vector3(-pillarX, 0f, z), 0f, 0f, pillarsRoot);
                BuilderUtils.PlaceGrounded(PillarPrefab, new Vector3(pillarX, 0f, z), 0f, 0f, pillarsRoot);
            }

            // Estrado do trono
            Material stone = BuilderUtils.CreateOrLoadMaterial(StoneMaterialPath, new Color(0.45f, 0.43f, 0.41f));
            Transform daisRoot = BuilderUtils.NewChild("Dais", throneRoot);
            float daisCenterZ = halfD - 2.6f;
            context.DaisCenterZ = daisCenterZ;
            BuilderUtils.CreateBox("DaisStep_Lower", new Vector3(0f, 0.13f, daisCenterZ - 0.6f), new Vector3(7.0f, 0.26f, 4.8f), stone, daisRoot);
            BuilderUtils.CreateBox("DaisStep_Upper", new Vector3(0f, 0.26f, daisCenterZ), new Vector3(5.6f, 0.52f, 3.6f), stone, daisRoot);
            context.DaisTopY = 0.52f;

            // Tapete da porta principal até o degrau do estrado
            Transform carpetRoot = BuilderUtils.NewChild("Carpet", throneRoot);
            BuilderUtils.BuildCarpetRun(CarpetPrefab, -halfD + 1.0f, daisCenterZ - 2.7f, carpetRoot);

            // Trono
            BuildThrone(context, context.ActorsRoot);

            var throneFocus = new GameObject("ThroneFocus").transform;
            throneFocus.SetParent(envRoot);
            throneFocus.position = new Vector3(0f, 1.1f, daisCenterZ);
            context.ThroneFocus = throneFocus;

            // Guardas decorativos e adereços
            Transform propsRoot = BuilderUtils.NewChild("Props", throneRoot);
            BuilderUtils.PlaceGrounded(GuardPrefab, new Vector3(-3.9f, 0f, daisCenterZ - 3.4f), 0f, 180f, propsRoot);
            BuilderUtils.PlaceGrounded(GuardPrefab, new Vector3(3.9f, 0f, daisCenterZ - 3.4f), 0f, 180f, propsRoot);
            BuilderUtils.PlaceGrounded(CandleholderPrefab, new Vector3(-2.4f, 0f, daisCenterZ - 3.6f), 0f, 0f, propsRoot);
            BuilderUtils.PlaceGrounded(CandleholderPrefab, new Vector3(2.4f, 0f, daisCenterZ - 3.6f), 0f, 0f, propsRoot);
            BuilderUtils.PlaceGrounded(BarrelPrefab, new Vector3(-halfW + 1.5f, 0f, -halfD + 1.6f), 0f, 0f, propsRoot);
            BuilderUtils.PlaceGrounded(BarrelPrefab, new Vector3(halfW - 1.5f, 0f, -halfD + 1.6f), 0f, 25f, propsRoot);

            // Tochas nas paredes laterais (evitando a porta do corredor em z = 0)
            Transform lightsRoot = BuilderUtils.NewChild("Lights", throneRoot);
            float torchX = halfW - 0.55f;
            float[] torchZs = { -roomDepth * 0.35f, -roomDepth * 0.15f, roomDepth * 0.15f, roomDepth * 0.35f };
            foreach (float z in torchZs)
            {
                BuilderUtils.PlaceCenterAt(TorchPrefab, new Vector3(torchX, 2.0f, z), -90f, lightsRoot);
                BuilderUtils.PlaceCenterAt(TorchPrefab, new Vector3(-torchX, 2.0f, z), 90f, lightsRoot);
                BuilderUtils.CreateTorchLight(new Vector3(torchX - 0.6f, 2.3f, z), lightsRoot);
                BuilderUtils.CreateTorchLight(new Vector3(-torchX + 0.6f, 2.3f, z), lightsRoot);
            }

            // Luz dedicada do trono: um facho quente que desce sobre o estrado,
            // fazendo do trono o ponto focal do salão.
            var throneSpotGo = new GameObject("ThroneSpot", typeof(Light));
            throneSpotGo.transform.SetParent(lightsRoot, true);
            throneSpotGo.transform.position = new Vector3(0f, 5.4f, daisCenterZ - 2.8f);
            throneSpotGo.transform.LookAt(new Vector3(0f, 1.0f, daisCenterZ + 0.3f));
            Light throneSpot = throneSpotGo.GetComponent<Light>();
            throneSpot.type = LightType.Spot;
            throneSpot.color = new Color(1f, 0.85f, 0.63f);
            throneSpot.intensity = 2.2f;
            throneSpot.range = 13f;
            throneSpot.spotAngle = 52f;
            throneSpot.shadows = LightShadows.Soft;

            // Heráldica do salão: estandartes vinho atrás do trono, nos pilares
            // e flanqueando a porta leste (que leva aos aposentos).
            Material gold = BuilderUtils.CreateOrLoadMaterial(GoldMaterialPath, BuilderUtils.Gold);
            Material wood = BuilderUtils.CreateOrLoadMaterial(WoodMaterialPath, BuilderUtils.WoodDark);
            Material wine = BuilderUtils.CreateOrLoadMaterial(MessengerMaterialPath, BuilderUtils.Wine);
            Material blue = BuilderUtils.CreateOrLoadMaterial(RoyalBlueMaterialPath, RoyalBlue);
            Transform heraldryRoot = BuilderUtils.NewChild("Heraldry", throneRoot);

            BuildBanner("Banner_Throne_L", new Vector3(-2.8f, 3.15f, halfD - 0.25f), 0f, wine, gold, wood, 0.95f, 2.0f, heraldryRoot);
            BuildBanner("Banner_Throne_R", new Vector3(2.8f, 3.15f, halfD - 0.25f), 0f, wine, gold, wood, 0.95f, 2.0f, heraldryRoot);

            foreach (float z in new[] { -roomDepth * 0.2f, roomDepth * 0.2f })
            {
                BuildBanner("Banner_Pillar_W", new Vector3(-(pillarX - 0.5f), 3.0f, z), 90f, wine, gold, wood, 0.7f, 1.5f, heraldryRoot);
                BuildBanner("Banner_Pillar_E", new Vector3(pillarX - 0.5f, 3.0f, z), 90f, wine, gold, wood, 0.7f, 1.5f, heraldryRoot);
            }

            // Porta leste: estandartes azuis sinalizam o caminho para os aposentos.
            BuildBanner("Banner_EastDoor_N", new Vector3(halfW - 0.3f, 3.0f, 2.4f), 90f, blue, gold, wood, 0.6f, 1.3f, heraldryRoot);
            BuildBanner("Banner_EastDoor_S", new Vector3(halfW - 0.3f, 3.0f, -2.4f), 90f, blue, gold, wood, 0.6f, 1.3f, heraldryRoot);
            BuildSign("Aposentos  ›", new Vector3(halfW - 0.3f, 2.75f, 0f), 90f, heraldryRoot);
        }

        private static void BuildThrone(BuildContext context, Transform parent)
        {
            var throneAsset = AssetDatabase.LoadAssetAtPath<GameObject>(ThroneModelPath);
            if (throneAsset == null)
            {
                Debug.LogWarning("[ThroneRoomBuilder] Throne.fbx não encontrado em " + ThroneModelPath);
                return;
            }

            var throne = (GameObject)PrefabUtility.InstantiatePrefab(throneAsset);
            throne.name = "Throne";
            throne.transform.SetParent(parent, true);
            throne.transform.rotation = Quaternion.Euler(0f, 180f, 0f); // de frente para a porta

            Bounds bounds = BuilderUtils.MeasureBounds(throne);
            if (bounds.size.y > 0.01f)
            {
                float scaleFactor = 2.2f / bounds.size.y;
                throne.transform.localScale = throne.transform.localScale * scaleFactor;
            }

            BuilderUtils.MoveSoBounds(throne, new Vector3(0f, 0f, context.DaisCenterZ + 0.3f), context.DaisTopY, true);
            ApplyThroneMaterials(throne);
        }

        private static void ApplyThroneMaterials(GameObject throne)
        {
            var lambert3 = AssetDatabase.LoadAssetAtPath<Material>(ThroneMatLambert3);
            var lambert4 = AssetDatabase.LoadAssetAtPath<Material>(ThroneMatLambert4);
            if (lambert3 == null && lambert4 == null)
            {
                return;
            }

            foreach (MeshRenderer renderer in throne.GetComponentsInChildren<MeshRenderer>())
            {
                Material[] materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    string materialName = materials[i] != null ? materials[i].name : string.Empty;
                    if (lambert4 != null && materialName.Contains("lambert4"))
                    {
                        materials[i] = lambert4;
                    }
                    else if (lambert3 != null)
                    {
                        materials[i] = lambert3;
                    }
                }

                renderer.sharedMaterials = materials;
            }
        }

        private static void BuildCorridorInterior(BuildContext context, Vector3 corridorCenter, Transform corridorRoot)
        {
            Transform lightsRoot = BuilderUtils.NewChild("Lights", corridorRoot);
            float wallZ = context.TileZ * 0.5f - 0.55f;
            BuilderUtils.PlaceCenterAt(TorchPrefab, new Vector3(corridorCenter.x - context.TileX, 2.0f, -wallZ), 0f, lightsRoot);
            BuilderUtils.PlaceCenterAt(TorchPrefab, new Vector3(corridorCenter.x + context.TileX, 2.0f, wallZ), 180f, lightsRoot);
            BuilderUtils.CreateTorchLight(new Vector3(corridorCenter.x - context.TileX, 2.3f, 0f), lightsRoot);
            BuilderUtils.CreateTorchLight(new Vector3(corridorCenter.x + context.TileX, 2.3f, 0f), lightsRoot);

            // Identidade dos destinos: placas sobre as portas e estandartes na cor
            // de cada sala (azul = quarto, verde = sala de estratégia).
            Material gold = BuilderUtils.CreateOrLoadMaterial(GoldMaterialPath, BuilderUtils.Gold);
            Material wood = BuilderUtils.CreateOrLoadMaterial(WoodMaterialPath, BuilderUtils.WoodDark);
            Material blue = BuilderUtils.CreateOrLoadMaterial(RoyalBlueMaterialPath, RoyalBlue);
            Material green = BuilderUtils.CreateOrLoadMaterial(ForestGreenMaterialPath, ForestGreen);
            Transform heraldryRoot = BuilderUtils.NewChild("Heraldry", corridorRoot);

            float doorWallZ = context.TileZ * 0.5f;
            // Porta norte → quarto do rei (legível por quem vem do sul).
            BuildSign("Aposentos Reais", new Vector3(corridorCenter.x, 2.6f, doorWallZ - 0.18f), 0f, heraldryRoot);
            BuildBanner("Banner_Bedroom_L", new Vector3(corridorCenter.x - 2.6f, 2.9f, doorWallZ - 0.18f), 0f, blue, gold, wood, 0.6f, 1.2f, heraldryRoot);
            BuildBanner("Banner_Bedroom_R", new Vector3(corridorCenter.x + 2.6f, 2.9f, doorWallZ - 0.18f), 0f, blue, gold, wood, 0.6f, 1.2f, heraldryRoot);

            // Porta sul → sala de estratégia (legível por quem vem do norte).
            BuildSign("Sala de Estratégia", new Vector3(corridorCenter.x, 2.6f, -doorWallZ + 0.18f), 180f, heraldryRoot);
            BuildBanner("Banner_Planning_L", new Vector3(corridorCenter.x - 2.6f, 2.9f, -doorWallZ + 0.18f), 0f, green, gold, wood, 0.6f, 1.2f, heraldryRoot);
            BuildBanner("Banner_Planning_R", new Vector3(corridorCenter.x + 2.6f, 2.9f, -doorWallZ + 0.18f), 0f, green, gold, wood, 0.6f, 1.2f, heraldryRoot);
        }

        private static void BuildBedroomInterior(BuildContext context, Transform bedroomRoot)
        {
            Vector3 center = context.BedroomCenter;
            float halfD = context.TileZ * 1.5f;
            float halfW = context.TileX * 1.5f;
            Material wood = BuilderUtils.CreateOrLoadMaterial(WoodMaterialPath, BuilderUtils.WoodDark);

            // Cama (wrapper sem rotação/escala para o collider de interação ficar alinhado ao mundo)
            var bedWrapper = new GameObject("Bed");
            bedWrapper.transform.SetParent(bedroomRoot, true);

            Vector3 bedSpot = new Vector3(center.x, 0f, center.z + halfD - 1.6f);
            bedWrapper.transform.position = bedSpot;
            GameObject bedModel = BuilderUtils.PlaceGrounded(BedPrefab, bedSpot, 0f, 180f, bedWrapper.transform);
            if (bedModel == null)
            {
                // Fallback: cama de caixas, caso o prefab não exista.
                Material blanket = BuilderUtils.CreateOrLoadMaterial(MessengerMaterialPath, BuilderUtils.Wine);
                BuilderUtils.CreateBox("BedBase", bedSpot + new Vector3(0f, 0.25f, 0f), new Vector3(2.0f, 0.5f, 1.3f), wood, bedWrapper.transform);
                BuilderUtils.CreateBox("BedBlanket", bedSpot + new Vector3(0f, 0.56f, 0f), new Vector3(1.9f, 0.14f, 1.2f), blanket, bedWrapper.transform);
            }
            else
            {
                // O bed1.prefab é binário (pivô/tamanho desconhecidos): recua a cama
                // se os bounds invadirem a parede norte do quarto.
                float wallInnerZ = center.z + halfD - 0.35f;
                Bounds placed = BuilderUtils.MeasureBounds(bedModel);
                if (placed.max.z > wallInnerZ)
                {
                    bedModel.transform.position += Vector3.back * (placed.max.z - wallInnerZ);
                }
            }

            // Travesseiro na cabeceira (sobre os bounds reais da cama)
            if (bedModel != null)
            {
                GameObject pillow = BuilderUtils.InstantiatePrefab(PillowPrefab, bedWrapper.transform);
                if (pillow != null)
                {
                    Bounds bedTop = BuilderUtils.MeasureBounds(bedModel);
                    BuilderUtils.MoveSoBounds(pillow, new Vector3(center.x, 0f, bedTop.max.z - 0.45f), bedTop.max.y - 0.05f, true);
                }
            }

            Bounds bedBounds = BuilderUtils.MeasureBounds(bedWrapper);
            var bedCollider = bedWrapper.AddComponent<BoxCollider>();
            bedCollider.center = bedBounds.center - bedWrapper.transform.position;
            bedCollider.size = bedBounds.size + new Vector3(0.3f, 0.5f, 0.3f);

            var bedInteractable = bedWrapper.AddComponent<BedInteractable>();
            bedInteractable.promptText = "Dormir";
            context.Bed = bedInteractable;

            // Adereços: o quarto é o espaço íntimo do príncipe — baú, criado-mudo
            // com vela, tapete e estandarte azul (cor de identidade da sala).
            Transform propsRoot = BuilderUtils.NewChild("Props", bedroomRoot);
            GameObject rug = BuilderUtils.InstantiatePrefab(CarpetAltPrefab, propsRoot);
            if (rug != null)
            {
                BuilderUtils.MoveSoBounds(rug, new Vector3(center.x, 0f, center.z - 0.5f), 0.015f, true);
            }

            BuilderUtils.PlaceGrounded(CandleholderPrefab, new Vector3(center.x - halfW + 0.9f, 0f, center.z + halfD - 0.9f), 0f, 0f, propsRoot);
            BuilderUtils.PlaceGrounded(ChestPrefab, new Vector3(center.x + halfW - 1.0f, 0f, center.z + halfD - 1.0f), 0f, 15f, propsRoot);
            BuilderUtils.PlaceGrounded(BoxPrefab, new Vector3(center.x - halfW + 1.0f, 0f, center.z - halfD + 1.0f), 0f, -20f, propsRoot);

            Vector3 nightstandSpot = new Vector3(center.x - 1.6f, 0f, center.z + halfD - 1.2f);
            BuilderUtils.CreateBox("Nightstand", nightstandSpot + new Vector3(0f, 0.3f, 0f), new Vector3(0.5f, 0.6f, 0.45f), wood, propsRoot);
            BuilderUtils.PlaceGrounded(CandlePrefab, nightstandSpot, 0.6f, 0f, propsRoot);

            Material gold = BuilderUtils.CreateOrLoadMaterial(GoldMaterialPath, BuilderUtils.Gold);
            Material blue = BuilderUtils.CreateOrLoadMaterial(RoyalBlueMaterialPath, RoyalBlue);
            BuildBanner("Banner_Bedroom", new Vector3(center.x, 3.0f, center.z + halfD - 0.22f), 0f, blue, gold, wood, 0.8f, 1.5f, propsRoot);

            // Luz mais íntima que o salão: tocha suave + vela do criado-mudo.
            Transform lightsRoot = BuilderUtils.NewChild("Lights", bedroomRoot);
            BuilderUtils.PlaceCenterAt(TorchPrefab, new Vector3(center.x + halfW - 0.55f, 2.0f, center.z), -90f, lightsRoot);
            BuilderUtils.CreateTorchLight(new Vector3(center.x + halfW - 1.1f, 2.3f, center.z), lightsRoot, 7f, 1.1f);
            BuilderUtils.CreateTorchLight(nightstandSpot + new Vector3(0f, 0.95f, 0f), lightsRoot, 4f, 0.85f);
        }

        private static void BuildPlanningRoomInterior(BuildContext context, Transform planningRoot)
        {
            Vector3 center = context.PlanningCenter;
            float halfW = context.TileX * 1.5f;
            float halfD = context.TileZ * 1.5f;

            Material wood = BuilderUtils.CreateOrLoadMaterial(WoodMaterialPath, BuilderUtils.WoodDark);
            Material parchment = BuilderUtils.CreateOrLoadMaterial(ParchmentMaterialPath, BuilderUtils.Parchment);
            Material wine = BuilderUtils.CreateOrLoadMaterial(MessengerMaterialPath, BuilderUtils.Wine);

            // Mesa de planejamento (interactable). O transform do root precisa ficar
            // na posição real da mesa: o PlanningBoardInteractable mede a distância
            // até o jogador por transform.position (root na origem fechava o painel
            // no mesmo frame em que abria).
            var tableRoot = new GameObject("PlanningTable");
            tableRoot.transform.SetParent(planningRoot, true);
            tableRoot.transform.position = center;

            BuilderUtils.CreateBox("TableTop", new Vector3(center.x, 0.88f, center.z), new Vector3(2.6f, 0.08f, 1.5f), wood, tableRoot.transform);
            BuilderUtils.CreateBox("Leg_1", new Vector3(center.x - 1.15f, 0.42f, center.z - 0.6f), new Vector3(0.12f, 0.84f, 0.12f), wood, tableRoot.transform);
            BuilderUtils.CreateBox("Leg_2", new Vector3(center.x + 1.15f, 0.42f, center.z - 0.6f), new Vector3(0.12f, 0.84f, 0.12f), wood, tableRoot.transform);
            BuilderUtils.CreateBox("Leg_3", new Vector3(center.x - 1.15f, 0.42f, center.z + 0.6f), new Vector3(0.12f, 0.84f, 0.12f), wood, tableRoot.transform);
            BuilderUtils.CreateBox("Leg_4", new Vector3(center.x + 1.15f, 0.42f, center.z + 0.6f), new Vector3(0.12f, 0.84f, 0.12f), wood, tableRoot.transform);
            BuilderUtils.CreateBox("Map", new Vector3(center.x, 0.935f, center.z), new Vector3(1.8f, 0.02f, 1.0f), parchment, tableRoot.transform);
            BuilderUtils.CreateBox("Marker_1", new Vector3(center.x - 0.45f, 0.985f, center.z + 0.2f), new Vector3(0.08f, 0.08f, 0.08f), wine, tableRoot.transform);
            BuilderUtils.CreateBox("Marker_2", new Vector3(center.x + 0.3f, 0.985f, center.z - 0.15f), new Vector3(0.08f, 0.08f, 0.08f), wine, tableRoot.transform);

            var tableCollider = tableRoot.AddComponent<BoxCollider>();
            tableCollider.center = new Vector3(0f, 0.6f, 0f);
            tableCollider.size = new Vector3(3.0f, 1.4f, 2.0f);

            var board = tableRoot.AddComponent<PlanningBoardInteractable>();
            board.promptText = "Consultar o mapa do principado";
            context.Board = board;

            // Adereços: sala de guerra — armas, mapa iluminado, estandarte verde.
            Transform propsRoot = BuilderUtils.NewChild("Props", planningRoot);
            BuilderUtils.PlaceGrounded(WeaponStandPrefab, new Vector3(center.x + halfW - 1.1f, 0f, center.z - halfD + 1.1f), 0f, 0f, propsRoot);
            BuilderUtils.PlaceGrounded(BarrelPrefab, new Vector3(center.x - halfW + 1.0f, 0f, center.z - halfD + 1.0f), 0f, 40f, propsRoot);
            BuilderUtils.PlaceGrounded(CandleholderPrefab, new Vector3(center.x - halfW + 0.9f, 0f, center.z - halfD + 0.9f), 0f, 0f, propsRoot);
            BuilderUtils.PlaceGrounded(CandleAltPrefab, new Vector3(center.x + 0.95f, 0f, center.z + 0.5f), 0.92f, 0f, propsRoot);

            GameObject warRug = BuilderUtils.InstantiatePrefab(Carpet2Prefab, propsRoot);
            if (warRug != null)
            {
                BuilderUtils.MoveSoBounds(warRug, new Vector3(center.x, 0f, center.z), 0.015f, true);
            }

            Material gold = BuilderUtils.CreateOrLoadMaterial(GoldMaterialPath, BuilderUtils.Gold);
            Material green = BuilderUtils.CreateOrLoadMaterial(ForestGreenMaterialPath, ForestGreen);
            BuildBanner("Banner_Planning", new Vector3(center.x, 3.0f, center.z - halfD + 0.22f), 0f, green, gold, wood, 0.8f, 1.5f, propsRoot);

            Transform lightsRoot = BuilderUtils.NewChild("Lights", planningRoot);
            BuilderUtils.PlaceCenterAt(TorchPrefab, new Vector3(center.x + halfW - 0.55f, 2.0f, center.z), -90f, lightsRoot);
            BuilderUtils.CreateTorchLight(new Vector3(center.x + halfW - 1.1f, 2.3f, center.z), lightsRoot);
            BuilderUtils.CreateTorchLight(new Vector3(center.x, 1.7f, center.z), lightsRoot, 5f, 1.0f);
        }

        // ------------------------------------------------------------------
        // Jogador
        // ------------------------------------------------------------------

        private static void BuildPlayer(BuildContext context)
        {
            var playerGo = new GameObject("Player");
            playerGo.transform.SetPositionAndRotation(context.Day1PlayerSpawn.position, context.Day1PlayerSpawn.rotation);

            var characterController = playerGo.AddComponent<CharacterController>();
            characterController.height = 1.8f;
            characterController.radius = 0.35f;
            characterController.center = new Vector3(0f, 0.95f, 0f);
            characterController.stepOffset = 0.4f;
            characterController.slopeLimit = 50f;

            var head = new GameObject("Head").transform;
            head.SetParent(playerGo.transform, false);
            head.localPosition = new Vector3(0f, 1.62f, 0f);
            context.PlayerHead = head;

            var playerController = playerGo.AddComponent<PlayerController>();
            playerController.headAnchor = head;
            context.Player = playerController;

            context.Interactor = playerGo.AddComponent<PlayerInteractor>();
            context.Interactor.playerController = playerController;
        }

        // ------------------------------------------------------------------
        // Câmera e anchors
        // ------------------------------------------------------------------

        private static void BuildCameras(BuildContext context)
        {
            Transform camerasRoot = new GameObject("Cameras").transform;

            var cameraGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraGo.tag = "MainCamera";
            cameraGo.transform.SetParent(camerasRoot, true);
            Camera camera = cameraGo.GetComponent<Camera>();
            camera.fieldOfView = 55f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 200f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.05f, 0.05f, 0.07f);
            context.Camera = camera;

            // Plano aberto centrado: acima do trono, olhando o salão e a porta
            // (POV do governante, simétrico — usado enquanto a mensageira entra).
            var wideAnchor = new GameObject("CameraAnchor_WideIntro").transform;
            wideAnchor.SetParent(camerasRoot, true);
            wideAnchor.position = new Vector3(0f, 4.6f, context.DaisCenterZ + 1.2f);
            wideAnchor.LookAt(new Vector3(0f, 0.8f, -context.ThroneHalfD * 0.5f));
            context.WideAnchor = wideAnchor;

            // Dolly de abertura: começa na porta principal, DE FRENTE para o trono,
            // e avança lentamente pelo tapete até um plano frontal e imponente.
            var dollyStart = new GameObject("CameraAnchor_IntroDollyStart").transform;
            dollyStart.SetParent(camerasRoot, true);
            dollyStart.position = new Vector3(0f, 2.4f, -context.ThroneHalfD + 2.2f);
            dollyStart.LookAt(new Vector3(0f, 1.6f, context.DaisCenterZ));
            context.IntroDollyStart = dollyStart;

            var dollyEnd = new GameObject("CameraAnchor_IntroDollyEnd").transform;
            dollyEnd.SetParent(camerasRoot, true);
            dollyEnd.position = new Vector3(0f, 1.7f, context.DaisCenterZ - 7.0f);
            dollyEnd.LookAt(new Vector3(0f, 1.5f, context.DaisCenterZ));
            context.IntroDollyEnd = dollyEnd;

            // Vista cênica do menu inicial: diagonal pela colunata, mirando o trono.
            var menuAnchor = new GameObject("CameraAnchor_MenuView").transform;
            menuAnchor.SetParent(camerasRoot, true);
            menuAnchor.position = new Vector3(-context.ThroneHalfW + 2.8f, 3.1f, -context.ThroneHalfD * 0.35f);
            menuAnchor.LookAt(new Vector3(0f, 1.3f, context.DaisCenterZ));
            context.MenuViewAnchor = menuAnchor;

            // Enquadramento semi-frontal do NPC parado diante do trono.
            Vector3 stop = context.StopPoint.position;
            var frontAnchor = new GameObject("CameraAnchor_MessengerFront").transform;
            frontAnchor.SetParent(camerasRoot, true);
            frontAnchor.position = new Vector3(stop.x + 1.0f, 1.55f, stop.z + 2.3f);
            frontAnchor.LookAt(new Vector3(stop.x, 1.35f, stop.z));
            context.FrontAnchor = frontAnchor;

            // A cena abre na vista do menu (o jogo começa na tela inicial).
            cameraGo.transform.SetPositionAndRotation(menuAnchor.position, menuAnchor.rotation);
        }

        // ------------------------------------------------------------------
        // UI
        // ------------------------------------------------------------------

        private static UiRefs BuildUserInterface()
        {
            var ui = new UiRefs();

            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            Transform root = canvasGo.transform;
            ui.VariablesPanel = BuildVariablesPanel(root);
            ui.Notification = BuildNotificationPanel(root);
            ui.DialoguePanel = BuildDialoguePanel(root);
            ui.ChoicePanel = BuildChoicePanel(root);
            ui.Consequence = BuildConsequencePanel(root);
            ui.Crosshair = BuildCrosshair(root);
            ui.Prompt = BuildInteractionPrompt(root);
            ui.Banner = BuildDayBanner(root);
            ui.StatusButton = BuildKingdomStatusButton(root, ui.VariablesPanel);
            ui.Summary = BuildDaySummaryPanel(root);
            ui.Ending = BuildEndingPanel(root);
            ui.MainMenu = BuildMainMenu(root);
            ui.Credits = BuildCreditsPanel(root);
            // O fader é o último irmão: cobre tudo durante as transições.
            ui.ScreenFader = BuildScreenFader(root);
            return ui;
        }

        private static KingdomStatusButtonUI BuildKingdomStatusButton(Transform canvas, VariablesPanelUI variablesPanel)
        {
            Image panel = BuilderUtils.CreatePanel("KingdomStatusButton", canvas, BuilderUtils.PanelBg);
            BuilderUtils.SetRect(panel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -20f), new Vector2(210f, 44f));
            BuilderUtils.AddGoldOutline(panel.gameObject);

            var button = panel.gameObject.AddComponent<Button>();
            button.targetGraphic = panel;

            TextMeshProUGUI label = BuilderUtils.CreateText("Label", panel.transform, "PRINCIPADO  [M]", 18f, BuilderUtils.Gold, TextAlignmentOptions.Center, FontStyles.Bold);
            var labelRect = label.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(8f, 4f);
            labelRect.offsetMax = new Vector2(-8f, -4f);

            var group = panel.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;

            var statusButton = panel.gameObject.AddComponent<KingdomStatusButtonUI>();
            statusButton.panel = variablesPanel;
            statusButton.button = button;
            statusButton.group = group;
            return statusButton;
        }

        private static ScreenFaderUI BuildScreenFader(Transform canvas)
        {
            Image black = BuilderUtils.CreatePanel("ScreenFader", canvas, Color.black);
            var rect = black.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var group = black.gameObject.AddComponent<CanvasGroup>();
            // Começa preto: o GameFlowManager faz o fade-in de abertura do menu.
            group.alpha = 1f;
            group.interactable = false;
            group.blocksRaycasts = true;

            var fader = black.gameObject.AddComponent<ScreenFaderUI>();
            fader.group = group;
            return fader;
        }

        private static VariablesPanelUI BuildVariablesPanel(Transform canvas)
        {
            Image panel = BuilderUtils.CreatePanel("VariablesPanel", canvas, BuilderUtils.PanelBg);
            BuilderUtils.SetRect(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(380f, 500f));
            BuilderUtils.AddOrnateFrame(panel.gameObject);

            var layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(20, 20, 14, 14);
            layout.spacing = 6f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            TextMeshProUGUI title = BuilderUtils.CreateText("Title", panel.transform, "PRINCIPADO", 26f, BuilderUtils.Gold, TextAlignmentOptions.Center, FontStyles.Bold);
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;

            var panelUi = panel.gameObject.AddComponent<VariablesPanelUI>();
            var rows = new System.Collections.Generic.List<VariableRowUI>();

            foreach (KingdomVariable variable in System.Enum.GetValues(typeof(KingdomVariable)))
            {
                var rowGo = new GameObject("Row_" + variable, typeof(RectTransform));
                rowGo.transform.SetParent(panel.transform, false);
                rowGo.AddComponent<LayoutElement>().preferredHeight = 34f;

                TextMeshProUGUI label = BuilderUtils.CreateText("Label", rowGo.transform, KingdomStateManager.GetDisplayName(variable), 20f, BuilderUtils.Parchment, TextAlignmentOptions.Left);
                BuilderUtils.SetRect(label.rectTransform, new Vector2(0f, 0f), new Vector2(0.72f, 1f), new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);

                TextMeshProUGUI value = BuilderUtils.CreateText("Value", rowGo.transform, KingdomStateManager.GetInitialValue(variable).ToString(), 20f, Color.white, TextAlignmentOptions.Right, FontStyles.Bold);
                BuilderUtils.SetRect(value.rectTransform, new Vector2(0.72f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), Vector2.zero, Vector2.zero);

                var rowUi = rowGo.AddComponent<VariableRowUI>();
                rowUi.variable = variable;
                rowUi.labelText = label;
                rowUi.valueText = value;
                rows.Add(rowUi);
            }

            TextMeshProUGUI hint = BuilderUtils.CreateText("Hint", panel.transform, "Tecla M (ou E na mesa) abre e fecha", 15f, new Color(BuilderUtils.Gold.r, BuilderUtils.Gold.g, BuilderUtils.Gold.b, 0.8f), TextAlignmentOptions.Center, FontStyles.Italic);
            hint.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            panelUi.rows = rows.ToArray();
            panel.gameObject.SetActive(false);
            return panelUi;
        }

        private static NotificationUI BuildNotificationPanel(Transform canvas)
        {
            Image panel = BuilderUtils.CreatePanel("NotificationPanel", canvas, BuilderUtils.PanelBg);
            BuilderUtils.SetRect(panel.rectTransform, Vector2.one, Vector2.one, Vector2.one, new Vector2(-20f, -20f), new Vector2(520f, 70f));
            BuilderUtils.AddGoldOutline(panel.gameObject);

            var group = panel.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;

            TextMeshProUGUI message = BuilderUtils.CreateText("Message", panel.transform, string.Empty, 20f, BuilderUtils.Gold, TextAlignmentOptions.Center);
            var messageRect = message.rectTransform;
            messageRect.anchorMin = Vector2.zero;
            messageRect.anchorMax = Vector2.one;
            messageRect.offsetMin = new Vector2(14f, 8f);
            messageRect.offsetMax = new Vector2(-14f, -8f);

            var notification = panel.gameObject.AddComponent<NotificationUI>();
            notification.messageText = message;
            notification.group = group;
            return notification;
        }

        private static DialoguePanelUI BuildDialoguePanel(Transform canvas)
        {
            Image panel = BuilderUtils.CreatePanel("DialoguePanel", canvas, new Color(BuilderUtils.PanelBg.r, BuilderUtils.PanelBg.g, BuilderUtils.PanelBg.b, 0.9f));
            var rect = panel.rectTransform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 18f);
            rect.sizeDelta = new Vector2(-560f, 190f);
            BuilderUtils.AddOrnateFrame(panel.gameObject);

            TextMeshProUGUI speaker = BuilderUtils.CreateText("SpeakerName", panel.transform, "Isabetta", 24f, BuilderUtils.Gold, TextAlignmentOptions.Left, FontStyles.Bold);
            BuilderUtils.SetRect(speaker.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -12f), new Vector2(420f, 32f));

            TextMeshProUGUI body = BuilderUtils.CreateText("BodyText", panel.transform, string.Empty, 22f, BuilderUtils.BodyTextColor, TextAlignmentOptions.TopLeft);
            var bodyRect = body.rectTransform;
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(24f, 16f);
            bodyRect.offsetMax = new Vector2(-24f, -52f);

            TextMeshProUGUI indicator = BuilderUtils.CreateText("ContinueIndicator", panel.transform, "»", 28f, BuilderUtils.Gold, TextAlignmentOptions.Center);
            BuilderUtils.SetRect(indicator.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-20f, 8f), new Vector2(36f, 32f));
            indicator.gameObject.SetActive(false);

            // Retrato 2D do falante: moldura apoiada sobre a borda superior esquerda
            // da caixa, estilo visual novel (não desloca o layout do texto).
            Image frame = BuilderUtils.CreatePanel("PortraitFrame", panel.transform, BuilderUtils.WoodDark);
            BuilderUtils.SetRect(frame.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(26f, -4f), new Vector2(150f, 186f));
            BuilderUtils.AddOrnateFrame(frame.gameObject);

            Image portrait = BuilderUtils.CreatePanel("Portrait", frame.transform, Color.white);
            var portraitRect = portrait.rectTransform;
            portraitRect.anchorMin = Vector2.zero;
            portraitRect.anchorMax = Vector2.one;
            portraitRect.offsetMin = new Vector2(6f, 6f);
            portraitRect.offsetMax = new Vector2(-6f, -6f);
            portrait.preserveAspect = true;
            portrait.raycastTarget = false;

            frame.gameObject.SetActive(false);

            var dialogue = panel.gameObject.AddComponent<DialoguePanelUI>();
            dialogue.speakerNameText = speaker;
            dialogue.bodyText = body;
            dialogue.continueIndicator = indicator;
            dialogue.portraitImage = portrait;
            dialogue.portraitFrame = frame.gameObject;
            dialogue.charactersPerSecond = 40f;

            panel.gameObject.SetActive(false);
            return dialogue;
        }

        private static ChoicePanelUI BuildChoicePanel(Transform canvas)
        {
            Image panel = BuilderUtils.CreatePanel("ChoicePanel", canvas, new Color(BuilderUtils.PanelBg.r, BuilderUtils.PanelBg.g, BuilderUtils.PanelBg.b, 0.93f));
            BuilderUtils.SetRect(panel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 228f), new Vector2(720f, 100f));
            BuilderUtils.AddOrnateFrame(panel.gameObject);

            var layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(18, 18, 16, 16);
            layout.spacing = 10f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var fitter = panel.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            TextMeshProUGUI title = BuilderUtils.CreateText("Title", panel.transform, string.Empty, 25f, BuilderUtils.Gold, TextAlignmentOptions.Center, FontStyles.Bold);
            TextMeshProUGUI question = BuilderUtils.CreateText("Question", panel.transform, string.Empty, 21f, BuilderUtils.Parchment, TextAlignmentOptions.Center);

            var buttons = new Button[4];
            var labels = new TextMeshProUGUI[4];
            for (int i = 0; i < 4; i++)
            {
                buttons[i] = BuilderUtils.CreateButton(panel.transform, "Choice_" + (i + 1), string.Empty, 54f, out labels[i]);
            }

            var choicePanel = panel.gameObject.AddComponent<ChoicePanelUI>();
            choicePanel.titleText = title;
            choicePanel.questionText = question;
            choicePanel.choiceButtons = buttons;
            choicePanel.choiceLabels = labels;

            panel.gameObject.SetActive(false);
            return choicePanel;
        }

        private static ConsequenceUI BuildConsequencePanel(Transform canvas)
        {
            Image panel = BuilderUtils.CreatePanel("ConsequencePanel", canvas, new Color(BuilderUtils.PanelBg.r, BuilderUtils.PanelBg.g, BuilderUtils.PanelBg.b, 0.95f));
            BuilderUtils.SetRect(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(660f, 100f));
            BuilderUtils.AddOrnateFrame(panel.gameObject);

            var layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(22, 22, 20, 20);
            layout.spacing = 14f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var fitter = panel.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            TextMeshProUGUI narrative = BuilderUtils.CreateText("ConsequenceText", panel.transform, string.Empty, 22f, BuilderUtils.Parchment, TextAlignmentOptions.Center, FontStyles.Italic);
            TextMeshProUGUI summary = BuilderUtils.CreateText("DeltaSummary", panel.transform, string.Empty, 20f, Color.white, TextAlignmentOptions.Center);

            TextMeshProUGUI buttonLabel;
            Button continueButton = BuilderUtils.CreateButton(panel.transform, "ContinueButton", "Continuar", 50f, out buttonLabel);

            var consequence = panel.gameObject.AddComponent<ConsequenceUI>();
            consequence.consequenceText = narrative;
            consequence.deltaSummaryText = summary;
            consequence.continueButton = continueButton;

            panel.gameObject.SetActive(false);
            return consequence;
        }

        private static CrosshairUI BuildCrosshair(Transform canvas)
        {
            Image dot = BuilderUtils.CreatePanel("Crosshair", canvas, Color.white);
            BuilderUtils.SetRect(dot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(6f, 6f));
            dot.raycastTarget = false;

            var group = dot.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;

            var crosshair = dot.gameObject.AddComponent<CrosshairUI>();
            crosshair.group = group;
            return crosshair;
        }

        private static InteractionPromptUI BuildInteractionPrompt(Transform canvas)
        {
            Image panel = BuilderUtils.CreatePanel("InteractionPrompt", canvas, BuilderUtils.PanelBg);
            BuilderUtils.SetRect(panel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(560f, 48f));
            panel.raycastTarget = false;

            var group = panel.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;

            TextMeshProUGUI text = BuilderUtils.CreateText("PromptText", panel.transform, string.Empty, 20f, BuilderUtils.Parchment, TextAlignmentOptions.Center);
            var textRect = text.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(12f, 6f);
            textRect.offsetMax = new Vector2(-12f, -6f);

            var prompt = panel.gameObject.AddComponent<InteractionPromptUI>();
            prompt.promptText = text;
            prompt.group = group;
            return prompt;
        }

        private static DayBannerUI BuildDayBanner(Transform canvas)
        {
            var go = new GameObject("DayBanner", typeof(RectTransform));
            go.transform.SetParent(canvas, false);
            var rect = (RectTransform)go.transform;
            BuilderUtils.SetRect(rect, new Vector2(0.5f, 0.68f), new Vector2(0.5f, 0.68f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400f, 90f));

            var group = go.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;

            TextMeshProUGUI text = BuilderUtils.CreateText("BannerText", go.transform, string.Empty, 46f, BuilderUtils.Gold, TextAlignmentOptions.Center, FontStyles.Bold);
            var textRect = text.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var banner = go.AddComponent<DayBannerUI>();
            banner.bannerText = text;
            banner.group = group;
            return banner;
        }

        private static DaySummaryUI BuildDaySummaryPanel(Transform canvas)
        {
            // Backdrop fullscreen: o resumo da noite aparece sobre fundo escuro,
            // como uma página de crônica entre um dia e outro.
            Image backdrop = BuilderUtils.CreatePanel("DaySummaryPanel", canvas, new Color(0.02f, 0.018f, 0.025f, 0.96f));
            var backdropRect = backdrop.rectTransform;
            backdropRect.anchorMin = Vector2.zero;
            backdropRect.anchorMax = Vector2.one;
            backdropRect.offsetMin = Vector2.zero;
            backdropRect.offsetMax = Vector2.zero;

            Image panel = BuilderUtils.CreatePanel("SummaryCard", backdrop.transform, new Color(BuilderUtils.PanelBg.r, BuilderUtils.PanelBg.g, BuilderUtils.PanelBg.b, 0.97f));
            BuilderUtils.SetRect(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(800f, 100f));
            BuilderUtils.AddOrnateFrame(panel.gameObject);

            var layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(26, 26, 22, 22);
            layout.spacing = 16f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var fitter = panel.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            TextMeshProUGUI title = BuilderUtils.CreateText("Title", panel.transform, string.Empty, 28f, BuilderUtils.Gold, TextAlignmentOptions.Center, FontStyles.Bold);
            TextMeshProUGUI consequences = BuilderUtils.CreateText("Consequences", panel.transform, string.Empty, 20f, BuilderUtils.Parchment, TextAlignmentOptions.TopLeft);
            TextMeshProUGUI deltas = BuilderUtils.CreateText("Deltas", panel.transform, string.Empty, 20f, Color.white, TextAlignmentOptions.Center);

            TextMeshProUGUI buttonLabel;
            Button continueButton = BuilderUtils.CreateButton(panel.transform, "ContinueButton", "Continuar", 52f, out buttonLabel);

            // O componente fica no backdrop: Show/Hide ativa o conjunto inteiro.
            var summary = backdrop.gameObject.AddComponent<DaySummaryUI>();
            summary.titleText = title;
            summary.consequencesText = consequences;
            summary.deltasText = deltas;
            summary.continueButton = continueButton;

            backdrop.gameObject.SetActive(false);
            return summary;
        }

        private static EndingUI BuildEndingPanel(Transform canvas)
        {
            Image backdrop = BuilderUtils.CreatePanel("EndingPanel", canvas, new Color(0.043f, 0.039f, 0.047f, 0.98f));
            var backdropRect = backdrop.rectTransform;
            backdropRect.anchorMin = Vector2.zero;
            backdropRect.anchorMax = Vector2.one;
            backdropRect.offsetMin = Vector2.zero;
            backdropRect.offsetMax = Vector2.zero;

            Image card = BuilderUtils.CreatePanel("Container", backdrop.transform, new Color(BuilderUtils.PanelBg.r, BuilderUtils.PanelBg.g, BuilderUtils.PanelBg.b, 0.6f));
            GameObject container = card.gameObject;
            var containerRect = card.rectTransform;
            BuilderUtils.SetRect(containerRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(880f, 100f));
            BuilderUtils.AddOrnateFrame(container);

            var layout = container.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(20, 20, 20, 20);
            layout.spacing = 22f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var fitter = container.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            TextMeshProUGUI title = BuilderUtils.CreateText("Title", container.transform, string.Empty, 42f, BuilderUtils.Gold, TextAlignmentOptions.Center, FontStyles.Bold);
            TextMeshProUGUI narrative = BuilderUtils.CreateText("Narrative", container.transform, string.Empty, 23f, BuilderUtils.Parchment, TextAlignmentOptions.Center);
            TextMeshProUGUI finalValues = BuilderUtils.CreateText("FinalValues", container.transform, string.Empty, 17f, BuilderUtils.BodyTextColor, TextAlignmentOptions.Center);

            TextMeshProUGUI buttonLabel;
            Button restartButton = BuilderUtils.CreateButton(container.transform, "ContinueButton", "Continuar", 54f, out buttonLabel);

            var ending = backdrop.gameObject.AddComponent<EndingUI>();
            ending.titleText = title;
            ending.narrativeText = narrative;
            ending.finalValuesText = finalValues;
            ending.restartButton = restartButton;

            backdrop.gameObject.SetActive(false);
            return ending;
        }

        private static MainMenuUI BuildMainMenu(Transform canvas)
        {
            // Vinheta sobre a vista 3D do salão (a câmera do menu mira o trono).
            Image backdrop = BuilderUtils.CreatePanel("MainMenuPanel", canvas, new Color(0f, 0f, 0f, 0.52f));
            var backdropRect = backdrop.rectTransform;
            backdropRect.anchorMin = Vector2.zero;
            backdropRect.anchorMax = Vector2.one;
            backdropRect.offsetMin = Vector2.zero;
            backdropRect.offsetMax = Vector2.zero;

            Image bottomBand = BuilderUtils.CreatePanel("BottomBand", backdrop.transform, new Color(0.043f, 0.039f, 0.047f, 0.78f));
            BuilderUtils.SetRect(bottomBand.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 340f));
            bottomBand.raycastTarget = false;

            Image topBand = BuilderUtils.CreatePanel("TopBand", backdrop.transform, new Color(0.043f, 0.039f, 0.047f, 0.78f));
            BuilderUtils.SetRect(topBand.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 300f));
            topBand.raycastTarget = false;

            TextMeshProUGUI title = BuilderUtils.CreateText("Title", backdrop.transform, "O DILEMA DO PRÍNCIPE", 68f, BuilderUtils.Gold, TextAlignmentOptions.Center, FontStyles.Bold);
            title.characterSpacing = 8f;
            BuilderUtils.SetRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -90f), new Vector2(1500f, 90f));

            Image titleRule = BuilderUtils.CreatePanel("TitleRule", backdrop.transform, BuilderUtils.Gold);
            BuilderUtils.SetRect(titleRule.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -184f), new Vector2(620f, 3f));
            titleRule.raycastTarget = false;

            TextMeshProUGUI subtitle = BuilderUtils.CreateText("Subtitle", backdrop.transform,
                "Inspirado em “O Príncipe”, de Nicolau Maquiavel", 24f, BuilderUtils.Parchment, TextAlignmentOptions.Center, FontStyles.Italic);
            BuilderUtils.SetRect(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -200f), new Vector2(1200f, 40f));

            TextMeshProUGUI tagline = BuilderUtils.CreateText("Tagline", backdrop.transform,
                "Governe. Decida. Sobreviva.", 22f, BuilderUtils.BodyTextColor, TextAlignmentOptions.Center);
            BuilderUtils.SetRect(tagline.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 286f), new Vector2(900f, 34f));

            var buttonsGo = new GameObject("Buttons", typeof(RectTransform));
            buttonsGo.transform.SetParent(backdrop.transform, false);
            var buttonsRect = (RectTransform)buttonsGo.transform;
            BuilderUtils.SetRect(buttonsRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 80f), new Vector2(320f, 190f));

            var layout = buttonsGo.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 16f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            Button playButton = BuilderUtils.CreateButton(buttonsGo.transform, "PlayButton", "JOGAR", 60f, out TextMeshProUGUI playLabel);
            playLabel.fontSize = 26f;
            playLabel.fontStyle = FontStyles.Bold;
            playLabel.characterSpacing = 4f;

            Button quitButton = BuilderUtils.CreateButton(buttonsGo.transform, "QuitButton", "SAIR", 50f, out TextMeshProUGUI quitLabel);
            quitLabel.characterSpacing = 4f;

            var menu = backdrop.gameObject.AddComponent<MainMenuUI>();
            menu.playButton = playButton;
            menu.quitButton = quitButton;

            backdrop.gameObject.SetActive(false);
            return menu;
        }

        private static CreditsUI BuildCreditsPanel(Transform canvas)
        {
            Image backdrop = BuilderUtils.CreatePanel("CreditsPanel", canvas, new Color(0.043f, 0.039f, 0.047f, 0.985f));
            var backdropRect = backdrop.rectTransform;
            backdropRect.anchorMin = Vector2.zero;
            backdropRect.anchorMax = Vector2.one;
            backdropRect.offsetMin = Vector2.zero;
            backdropRect.offsetMax = Vector2.zero;

            var contentGo = new GameObject("Content", typeof(RectTransform));
            contentGo.transform.SetParent(backdrop.transform, false);
            var contentRect = (RectTransform)contentGo.transform;
            BuilderUtils.SetRect(contentRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(960f, 100f));

            var layout = contentGo.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 26f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var fitter = contentGo.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            AddCreditsBlock(contentGo.transform, "O DILEMA DO PRÍNCIPE", 46f, BuilderUtils.Gold, FontStyles.Bold);
            AddCreditsBlock(contentGo.transform, "Um jogo inspirado em “O Príncipe”,\nde Nicolau Maquiavel", 26f, BuilderUtils.Parchment, FontStyles.Italic);
            AddCreditsBlock(contentGo.transform, "— GOVERNAR É ESCOLHER —", 20f, BuilderUtils.Gold, FontStyles.Normal);
            AddCreditsBlock(contentGo.transform, "DESIGN E DESENVOLVIMENTO\nEquipe do Projeto 3D", 22f, BuilderUtils.BodyTextColor, FontStyles.Normal);
            AddCreditsBlock(contentGo.transform, "NARRATIVA E EVENTOS\nCrônicas do Principado de Valdorno", 22f, BuilderUtils.BodyTextColor, FontStyles.Normal);
            AddCreditsBlock(contentGo.transform, "CENÁRIO\nModular Castle Asset Pack", 22f, BuilderUtils.BodyTextColor, FontStyles.Normal);
            AddCreditsBlock(contentGo.transform, "TRONO\nThrone.fbx", 22f, BuilderUtils.BodyTextColor, FontStyles.Normal);
            AddCreditsBlock(contentGo.transform, "TIPOGRAFIA\nLiberation Sans (TextMesh Pro)", 22f, BuilderUtils.BodyTextColor, FontStyles.Normal);
            AddCreditsBlock(contentGo.transform, "“É melhor ser temido do que amado,\nse não puderdes ser ambos.”", 24f, BuilderUtils.Parchment, FontStyles.Italic);
            AddCreditsBlock(contentGo.transform, "OBRIGADO POR JOGAR", 34f, BuilderUtils.Gold, FontStyles.Bold);

            TextMeshProUGUI hint = BuilderUtils.CreateText("SkipHint", backdrop.transform, "Clique para pular", 16f,
                new Color(BuilderUtils.Parchment.r, BuilderUtils.Parchment.g, BuilderUtils.Parchment.b, 0.6f), TextAlignmentOptions.Right, FontStyles.Italic);
            BuilderUtils.SetRect(hint.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-28f, 18f), new Vector2(320f, 26f));

            var credits = backdrop.gameObject.AddComponent<CreditsUI>();
            credits.content = contentRect;

            backdrop.gameObject.SetActive(false);
            return credits;
        }

        private static void AddCreditsBlock(Transform parent, string text, float fontSize, Color color, FontStyles style)
        {
            TextMeshProUGUI block = BuilderUtils.CreateText("Block", parent, text, fontSize, color, TextAlignmentOptions.Center, style);
            block.gameObject.AddComponent<LayoutElement>();
        }

        // ------------------------------------------------------------------
        // Wiring
        // ------------------------------------------------------------------

        private static void WireSystems(BuildContext context, UiRefs ui, CampaignDefinitionSO campaign)
        {
            var systemsGo = new GameObject("Systems");

            var kingdomState = systemsGo.AddComponent<KingdomStateManager>();

            var eventManager = systemsGo.AddComponent<EventManager>();
            eventManager.kingdomState = kingdomState;

            var dayLedger = systemsGo.AddComponent<DayLedger>();
            dayLedger.eventManager = eventManager;

            var dialogueManager = systemsGo.AddComponent<DialogueManager>();
            dialogueManager.dialoguePanel = ui.DialoguePanel;

            var decisionManager = systemsGo.AddComponent<DecisionManager>();
            decisionManager.eventManager = eventManager;
            decisionManager.choicePanel = ui.ChoicePanel;

            var cameraDirector = systemsGo.AddComponent<CameraDirector>();
            cameraDirector.gameCamera = context.Camera;
            cameraDirector.wideIntroAnchor = context.WideAnchor;
            cameraDirector.messengerFrontAnchor = context.FrontAnchor;
            cameraDirector.introDollyStartAnchor = context.IntroDollyStart;
            cameraDirector.introDollyEndAnchor = context.IntroDollyEnd;
            cameraDirector.menuViewAnchor = context.MenuViewAnchor;
            cameraDirector.followTarget = context.PlayerHead;
            cameraDirector.transitionDuration = 1.5f;

            var npcSpawner = systemsGo.AddComponent<NpcSpawner>();
            npcSpawner.doorSpawnPoint = context.MainDoorSpawn;
            npcSpawner.midPoint = context.MidPoint;
            npcSpawner.stopPoint = context.StopPoint;
            npcSpawner.faceTarget = context.ThroneFocus;
            npcSpawner.npcRoot = context.ActorsRoot;
            npcSpawner.npcModel = LoadNpcModel("Assets/NPCGuard/source/Raja Selangor Berjalan.fbx");
            npcSpawner.npcMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/NPCGuard/NPCGuard.mat");
            npcSpawner.npcAnimatorController =
                AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/NPCGuard/NPCGuard.controller");
            // Ajustar no Inspector do NpcSpawner se o modelo aparecer fora de escala ou de costas.
            // O material/clipe/controller são gerados por Tools > Game Data > Configurar NPC Guard.
            npcSpawner.modelEulerOffset = Vector3.zero;
            npcSpawner.modelScale = Vector3.one;

            context.Interactor.viewCamera = context.Camera;
            context.Interactor.promptUI = ui.Prompt;

            context.Board.variablesPanel = ui.VariablesPanel;
            context.Board.player = context.Player.transform;
            ui.VariablesPanel.kingdomState = kingdomState;

            var flow = systemsGo.AddComponent<DayFlowController>();
            flow.kingdomState = kingdomState;
            flow.dialogueManager = dialogueManager;
            flow.decisionManager = decisionManager;
            flow.cameraDirector = cameraDirector;
            flow.dayLedger = dayLedger;
            flow.npcSpawner = npcSpawner;
            flow.player = context.Player;
            flow.bed = context.Bed;
            flow.planningBoard = context.Board;
            flow.notificationUI = ui.Notification;
            flow.consequenceUI = ui.Consequence;
            flow.dayBanner = ui.Banner;
            flow.daySummary = ui.Summary;
            flow.endingUI = ui.Ending;
            flow.crosshair = ui.Crosshair;
            flow.screenFader = ui.ScreenFader;
            flow.statusButton = ui.StatusButton;
            flow.campaign = campaign;
            flow.day1PlayerSpawn = context.Day1PlayerSpawn;
            flow.throneWakeSpawn = context.ThroneWakeSpawn;

            var gameFlow = systemsGo.AddComponent<GameFlowManager>();
            gameFlow.dayFlow = flow;
            gameFlow.cameraDirector = cameraDirector;
            gameFlow.player = context.Player;
            gameFlow.mainMenu = ui.MainMenu;
            gameFlow.creditsUI = ui.Credits;
            gameFlow.screenFader = ui.ScreenFader;
        }

        private static GameObject LoadNpcModel(string assetPath)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (model == null)
            {
                Debug.LogWarning($"[ThroneRoomBuilder] Modelo de NPC não encontrado em '{assetPath}'. " +
                                 "O spawner usará o visual procedural como fallback.");
            }
            return model;
        }

        private static void AddSceneToBuildSettings()
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            foreach (EditorBuildSettingsScene existing in EditorBuildSettings.scenes)
            {
                if (existing.path != ScenePath)
                {
                    scenes.Add(existing);
                }
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
