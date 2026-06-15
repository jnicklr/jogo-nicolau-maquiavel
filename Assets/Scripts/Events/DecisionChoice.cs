using System;
using UnityEngine;
using ThePrince.Kingdom;

namespace ThePrince.Events
{
    /// <summary>
    /// Uma opção de decisão dentro de um evento jogável: texto, efeitos no reino,
    /// consequência narrativa e, opcionalmente, o próximo evento da cadeia.
    /// </summary>
    [Serializable]
    public class DecisionChoice
    {
        public string choiceId;

        [TextArea(1, 3)]
        public string label;

        public KingdomEffect[] effects;

        [TextArea(2, 4)]
        public string consequenceText;

        [Tooltip("Evento encadeado após esta escolha (opcional). Vazio encerra a sequência.")]
        public EventDefinitionSO nextEvent;
    }
}
