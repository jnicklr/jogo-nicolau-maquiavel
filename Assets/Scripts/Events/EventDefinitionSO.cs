using UnityEngine;
using ThePrince.Dialogue;

namespace ThePrince.Events
{
    /// <summary>
    /// Definição autoral de um evento jogável. Designers criam novos eventos
    /// via Create > Kingdom > Event Definition, sem tocar em código.
    /// </summary>
    [CreateAssetMenu(menuName = "Kingdom/Event Definition", fileName = "EVT_000_NewEvent")]
    public class EventDefinitionSO : ScriptableObject
    {
        public string eventId;
        public string title;

        [Tooltip("Personagem que conduz a audiência (define nome e cor do NPC).")]
        public CharacterDefinitionSO speaker;

        [Tooltip("Falas apresentadas antes das escolhas.")]
        public DialogueLine[] introLines;

        [TextArea(2, 4)]
        public string questionText;

        public DecisionChoice[] choices;

        [Tooltip("Para eventos variantes: só são elegíveis se todas as condições valerem.")]
        public EventCondition[] conditions;
    }
}
