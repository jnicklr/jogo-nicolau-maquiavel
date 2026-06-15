using UnityEngine;

namespace ThePrince.Events
{
    /// <summary>
    /// Personagem da corte (lore + apresentação). A cor é usada na cápsula
    /// placeholder enquanto não houver modelos humanoides no projeto.
    /// </summary>
    [CreateAssetMenu(menuName = "Kingdom/Character Definition", fileName = "CHAR_New")]
    public class CharacterDefinitionSO : ScriptableObject
    {
        public string characterId;
        public string displayName;

        [TextArea(2, 4)]
        public string role;

        public Color capsuleColor = Color.gray;

        /// <summary>Retrato 2D exibido na caixa de diálogo (placeholder procedural, substituível por arte final).</summary>
        public Sprite portrait;
    }
}
