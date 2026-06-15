using UnityEngine;
using ThePrince.Events;

namespace ThePrince.NPC
{
    /// <summary>
    /// Monta o visual placeholder do NPC de corte: corpo (túnica), manto sobre os
    /// ombros e cabeça, nas cores do personagem. Sem modelos humanoides no projeto,
    /// a silhueta composta dá identidade medieval e é trivial de substituir depois
    /// (basta trocar esta fábrica por um prefab humanoide).
    /// </summary>
    public static class NpcVisualFactory
    {
        private static readonly Color SkinTone = new Color(0.784f, 0.627f, 0.494f); // #C8A07E

        /// <summary>Cria os primitives filhos no root (que deve estar com a base no chão, y = 0).</summary>
        public static void BuildVisual(GameObject root, CharacterDefinitionSO character)
        {
            Color baseColor = character != null ? character.capsuleColor : Color.gray;
            Color cloakColor = baseColor * 0.55f;
            cloakColor.a = 1f;

            // Corpo/túnica
            AddPrimitive(root.transform, PrimitiveType.Capsule, "Body",
                new Vector3(0f, 0.66f, 0f), new Vector3(0.5f, 0.62f, 0.5f), baseColor);

            // Manto sobre os ombros
            AddPrimitive(root.transform, PrimitiveType.Capsule, "Cloak",
                new Vector3(0f, 1.16f, -0.04f), new Vector3(0.66f, 0.28f, 0.5f), cloakColor);

            // Cabeça
            AddPrimitive(root.transform, PrimitiveType.Sphere, "Head",
                new Vector3(0f, 1.58f, 0f), new Vector3(0.42f, 0.42f, 0.42f), SkinTone);

            // Capuz/coifa atrás da cabeça, na cor do manto
            AddPrimitive(root.transform, PrimitiveType.Sphere, "Hood",
                new Vector3(0f, 1.60f, -0.08f), new Vector3(0.46f, 0.46f, 0.40f), cloakColor);
        }

        private static void AddPrimitive(Transform parent, PrimitiveType type, string name,
            Vector3 localPosition, Vector3 localScale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;

            // Um único collider no root cuida de raycast/interação.
            Collider partCollider = part.GetComponent<Collider>();
            if (partCollider != null)
            {
                Object.Destroy(partCollider);
            }

            part.GetComponent<MeshRenderer>().material.color = color;
        }
    }
}
