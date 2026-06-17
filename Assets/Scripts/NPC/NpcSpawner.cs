using UnityEngine;
using ThePrince.Events;
using ThePrince.Interaction;

namespace ThePrince.NPC
{
    /// <summary>
    /// Cria o NPC de audiência (visual composto pela NpcVisualFactory, nas cores
    /// do personagem) na porta principal e fornece os caminhos de entrada e saída.
    /// </summary>
    public class NpcSpawner : MonoBehaviour
    {
        public Transform doorSpawnPoint;
        public Transform midPoint;
        public Transform stopPoint;
        public Transform faceTarget;
        public Transform npcRoot;

        [Header("Modelo de NPC (guarda Mixamo)")]
        public GameObject npcModel;
        public Material npcMaterial;
        public RuntimeAnimatorController npcAnimatorController;
        public Vector3 modelEulerOffset = Vector3.zero;
        public Vector3 modelScale = Vector3.one;

        public AudienceNpc Spawn(CharacterDefinitionSO character)
        {
            var go = new GameObject("NPC_" + (character != null ? character.characterId : "Desconhecido"));
            if (npcRoot != null)
            {
                go.transform.SetParent(npcRoot, true);
            }

            // Root com a base no chão; o AudienceNpc preserva o Y ao andar.
            Vector3 spawn = doorSpawnPoint.position;
            go.transform.position = new Vector3(spawn.x, 0f, spawn.z);

            Animator animator = BuildBody(go, character);

            var capsule = go.AddComponent<CapsuleCollider>();
            capsule.center = new Vector3(0f, 0.95f, 0f);
            capsule.height = 1.9f;
            capsule.radius = 0.35f;

            var interactable = go.AddComponent<Interactable>();
            interactable.promptText = character != null ? "Falar com " + character.displayName : "Conversar";
            interactable.CanInteract = false;

            var audienceNpc = go.AddComponent<AudienceNpc>();
            audienceNpc.SetAnimator(animator);
            return audienceNpc;
        }

        /// <summary>
        /// Instancia o modelo do guarda e prepara o Animator de caminhada. Se nenhum
        /// modelo estiver atribuído, recai no visual procedural (NpcVisualFactory).
        /// Retorna o Animator do corpo (ou null no fallback).
        /// </summary>
        private Animator BuildBody(GameObject root, CharacterDefinitionSO character)
        {
            if (npcModel == null)
            {
                NpcVisualFactory.BuildVisual(root, character);
                return null;
            }

            GameObject body = Instantiate(npcModel);
            body.name = "Body";
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = Vector3.zero;
            body.transform.localRotation = Quaternion.Euler(modelEulerOffset);
            body.transform.localScale = modelScale;

            // Um único CapsuleCollider no root cuida do raycast/interação; remove
            // quaisquer colliders trazidos pelo modelo importado.
            foreach (Collider modelCollider in body.GetComponentsInChildren<Collider>(true))
            {
                Destroy(modelCollider);
            }

            // Aplica o material colorido a todos os renderers (caso o FBX importe sem material).
            if (npcMaterial != null)
            {
                foreach (Renderer renderer in body.GetComponentsInChildren<Renderer>(true))
                {
                    Material[] mats = renderer.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++)
                    {
                        mats[i] = npcMaterial;
                    }
                    renderer.sharedMaterials = mats;
                }
            }

            // Evita que o NPC "suma" por culling de bounds do skinned mesh.
            foreach (SkinnedMeshRenderer skinned in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                skinned.updateWhenOffscreen = true;
            }

            // Animator de caminhada; a posição é controlada por script (sem root motion).
            Animator animator = body.GetComponent<Animator>();
            if (animator == null)
            {
                animator = body.AddComponent<Animator>();
            }
            animator.runtimeAnimatorController = npcAnimatorController;
            animator.applyRootMotion = false;
            return animator;
        }

        public Vector3[] GetEntryPath()
        {
            return new[] { midPoint.position, stopPoint.position };
        }

        public Vector3[] GetExitPath()
        {
            return new[] { midPoint.position, doorSpawnPoint.position };
        }
    }
}
