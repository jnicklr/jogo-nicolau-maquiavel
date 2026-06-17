using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ThePrince.NPC;

namespace ThePrince.EditorTools
{
    /// <summary>
    /// Ferramentas de menu NÃO-destrutivas, separadas do "Build Throne Room" (que
    /// recria a cena do zero). Atualizam o banco da campanha e configuram o modelo de
    /// NPC (material, animação e Animator) sem reconstruir a sala — assim edições
    /// manuais feitas na cena não são perdidas.
    /// </summary>
    public static class GameDataTools
    {
        private const string ScenePath = "Assets/Scenes/ThroneRoom.unity";
        private const string RajaFbxPath = "Assets/NPCGuard/source/Raja Selangor Berjalan.fbx";
        private const string TexturePath = "Assets/NPCGuard/textures/texture_0.png";
        private const string MaterialPath = "Assets/NPCGuard/NPCGuard.mat";
        private const string ControllerPath = "Assets/NPCGuard/NPCGuard.controller";
        private const string WalkClipName = "Walk";

        /// <summary>
        /// Regrava os ScriptableObjects da campanha (personagens, eventos, dias, finais).
        /// Só mexe em assets — não toca na cena aberta.
        /// </summary>
        [MenuItem("Tools/Game Data/Atualizar Campanha & Personagens")]
        public static void UpdateCampaign()
        {
            CampaignDatabaseBuilder.BuildDatabase();
            AssetDatabase.SaveAssets();

            EditorUtility.DisplayDialog("Atualizar Campanha & Personagens",
                "Banco de dados regravado em Assets/Data (6 personagens, 16 eventos, 3 dias, 10 finais).\n\n" +
                "A cena não foi alterada.", "OK");
        }

        /// <summary>
        /// Configura o modelo do guarda (NPCGuard/Raja): material colorido a partir de
        /// texture_0, clipe de caminhada em loop, Animator Controller, e atribui modelo
        /// + controller ao NpcSpawner da cena ThroneRoom. Não reconstrói a sala.
        /// </summary>
        [MenuItem("Tools/Game Data/Configurar NPC Guard")]
        public static void ConfigureNpcGuard()
        {
            var importer = AssetImporter.GetAtPath(RajaFbxPath) as ModelImporter;
            if (importer == null)
            {
                EditorUtility.DisplayDialog("Configurar NPC Guard",
                    "FBX não encontrado em " + RajaFbxPath + ".\n\nConfirme que o asset foi importado.", "OK");
                return;
            }

            Material material = BuildMaterial();
            // Rig Humanoid: o esqueleto Mixamo mapeia limpo e o root motion é extraído do
            // corpo, permitindo a caminhada in-place (sem o snap-back do rig Generic).
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            EnsureWalkLoops(importer);
            importer.SaveAndReimport();

            AnimatorController controller = BuildAnimatorController();
            AssetDatabase.SaveAssets();

            AssignToSpawner(controller, material);
        }

        // ----------------------------------------------------------------------
        // Material (Standard) a partir da textura única do personagem
        // ----------------------------------------------------------------------

        private static Material BuildMaterial()
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath);
            if (texture == null)
            {
                Debug.LogWarning("[GameDataTools] Textura não encontrada em " + TexturePath +
                                 ". O material ficará sem albedo.");
            }

            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            material.mainTexture = texture;
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_Glossiness", 0.2f);
            EditorUtility.SetDirty(material);
            return material;
        }

        // ----------------------------------------------------------------------
        // Clipe de caminhada em loop
        // ----------------------------------------------------------------------

        private static void EnsureWalkLoops(ModelImporter importer)
        {
            ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
            if (clips == null || clips.Length == 0)
            {
                Debug.LogWarning("[GameDataTools] Nenhuma animação embutida encontrada em " + RajaFbxPath +
                                 ". O guarda não terá clipe de caminhada.");
                return;
            }

            ModelImporterClipAnimation walk = clips[0];
            walk.name = WalkClipName;
            walk.loopTime = true;
            walk.loopPose = true;
            // In-place: trava rotação e altura na pose; o XZ (não trava) vira root motion,
            // que é descartado por applyRootMotion = false → caminha no lugar, sem snap.
            walk.lockRootRotation = true;
            walk.lockRootHeightY = true;
            walk.lockRootPositionXZ = false;
            walk.keepOriginalOrientation = true;
            walk.keepOriginalPositionY = true;
            importer.clipAnimations = new[] { walk };
        }

        private static AnimationClip LoadWalkClip()
        {
            AnimationClip fallback = null;
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(RajaFbxPath))
            {
                if (asset is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                {
                    if (clip.name == WalkClipName)
                    {
                        return clip;
                    }
                    fallback = clip;
                }
            }
            return fallback;
        }

        // ----------------------------------------------------------------------
        // Animator Controller (estado único tocando o walk em loop)
        // ----------------------------------------------------------------------

        private static AnimatorController BuildAnimatorController()
        {
            AnimationClip walk = LoadWalkClip();
            if (walk == null)
            {
                Debug.LogWarning("[GameDataTools] Clipe de caminhada não encontrado; controller não criado.");
                return null;
            }

            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
            {
                AssetDatabase.DeleteAsset(ControllerPath);
            }
            return AnimatorController.CreateAnimatorControllerAtPathWithClip(ControllerPath, walk);
        }

        // ----------------------------------------------------------------------
        // Atribuição na cena (sem reconstruir a sala)
        // ----------------------------------------------------------------------

        private static void AssignToSpawner(AnimatorController controller, Material material)
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    return;
                }
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            var spawner = Object.FindFirstObjectByType<NpcSpawner>();
            if (spawner == null)
            {
                EditorUtility.DisplayDialog("Configurar NPC Guard",
                    "Nenhum NpcSpawner encontrado na cena " + ScenePath + ".\n\n" +
                    "Verifique se a cena foi construída (Tools > Build Throne Room).", "OK");
                return;
            }

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(RajaFbxPath);

            Undo.RecordObject(spawner, "Configurar NPC Guard");
            spawner.npcModel = model;
            spawner.npcMaterial = material;
            spawner.npcAnimatorController = controller;
            // modelEulerOffset / modelScale são preservados de propósito.
            EditorUtility.SetDirty(spawner);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            EditorUtility.DisplayDialog("Configurar NPC Guard",
                "NPC Guard configurado e cena salva.\n\n" +
                "Modelo: " + (model != null ? "OK" : "FALTANDO") + "\n" +
                "Controller (walk): " + (controller != null ? "OK" : "FALTANDO") + "\n" +
                "Material: " + MaterialPath + "\n\n" +
                "Ajuste escala/orientação no NpcSpawner se necessário (não foram alteradas).", "OK");
        }
    }
}
