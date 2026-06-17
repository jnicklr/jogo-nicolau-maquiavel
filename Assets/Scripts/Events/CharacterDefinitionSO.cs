using UnityEngine;

namespace ThePrince.Events
{
    /// <summary>Sexo do personagem, usado para escolher o modelo de NPC (guarda real).</summary>
    public enum CharacterGender
    {
        Male,
        Female
    }

    /// <summary>
    /// Personagem da corte (lore + apresentação). O gênero seleciona o modelo
    /// humanoide do NPC; a cor é apenas fallback do visual procedural antigo.
    /// </summary>
    [CreateAssetMenu(menuName = "Kingdom/Character Definition", fileName = "CHAR_New")]
    public class CharacterDefinitionSO : ScriptableObject
    {
        public string characterId;
        public string displayName;

        [TextArea(2, 4)]
        public string role;

        /// <summary>Define qual modelo de guarda (masculino/feminino) representa o NPC.</summary>
        public CharacterGender gender = CharacterGender.Male;

        /// <summary>Cor do visual procedural (NpcVisualFactory), usada só como fallback.</summary>
        public Color capsuleColor = Color.gray;

        /// <summary>Retrato 2D exibido na caixa de diálogo (placeholder procedural, substituível por arte final).</summary>
        public Sprite portrait;
    }
}
