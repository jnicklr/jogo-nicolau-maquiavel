using System;
using UnityEngine;
using ThePrince.Kingdom;

namespace ThePrince.Events
{
    /// <summary>
    /// Resultado da resolução de uma escolha: a escolha feita e o eventual próximo evento.
    /// </summary>
    public class ChoiceResult
    {
        public DecisionChoice Choice { get; }
        public EventDefinitionSO NextEvent { get; }

        public ChoiceResult(DecisionChoice choice, EventDefinitionSO nextEvent)
        {
            Choice = choice;
            NextEvent = nextEvent;
        }
    }

    /// <summary>
    /// Única ponte entre escolhas do jogador e o estado do reino.
    /// A UI nunca aplica efeitos diretamente.
    /// </summary>
    public class EventManager : MonoBehaviour
    {
        public KingdomStateManager kingdomState;

        /// <summary>Disparado após uma escolha ser resolvida (evento, escolha).</summary>
        public event Action<EventDefinitionSO, DecisionChoice> ChoiceResolved;

        public ChoiceResult ResolveChoice(EventDefinitionSO eventDefinition, int choiceIndex)
        {
            if (eventDefinition == null || eventDefinition.choices == null ||
                choiceIndex < 0 || choiceIndex >= eventDefinition.choices.Length)
            {
                Debug.LogError($"EventManager: escolha inválida ({choiceIndex}) para o evento '{(eventDefinition != null ? eventDefinition.eventId : "null")}'.");
                return null;
            }

            DecisionChoice choice = eventDefinition.choices[choiceIndex];
            kingdomState.ApplyEffects(choice.effects);
            ChoiceResolved?.Invoke(eventDefinition, choice);
            return new ChoiceResult(choice, choice.nextEvent);
        }
    }
}
