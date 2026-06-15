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

            NpcVisualFactory.BuildVisual(go, character);

            var capsule = go.AddComponent<CapsuleCollider>();
            capsule.center = new Vector3(0f, 0.95f, 0f);
            capsule.height = 1.9f;
            capsule.radius = 0.35f;

            var interactable = go.AddComponent<Interactable>();
            interactable.promptText = character != null ? "Falar com " + character.displayName : "Conversar";
            interactable.CanInteract = false;

            go.AddComponent<AudienceNpc>();
            return go.GetComponent<AudienceNpc>();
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
