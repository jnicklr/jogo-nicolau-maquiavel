using System;
using UnityEngine;
using ThePrince.Events;

namespace ThePrince.Dialogue
{
    /// <summary>
    /// Uma fala individual exibida na caixa de diálogo estilo RPG.
    /// </summary>
    [Serializable]
    public class DialogueLine
    {
        public string speakerName;

        /// <summary>Personagem falante (opcional): habilita o retrato 2D na UI. Narrador/príncipe podem usar só o nome.</summary>
        public CharacterDefinitionSO speaker;

        [TextArea(2, 5)]
        public string text;
    }
}
