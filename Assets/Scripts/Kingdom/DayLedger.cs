using System.Collections.Generic;
using UnityEngine;
using ThePrince.Events;

namespace ThePrince.Kingdom
{
    /// <summary>
    /// Crônica do dia: acumula os deltas líquidos e os textos de consequência
    /// das escolhas feitas, para o resumo exibido ao dormir.
    /// </summary>
    public class DayLedger : MonoBehaviour
    {
        public EventManager eventManager;

        private readonly Dictionary<KingdomVariable, int> _netDeltas = new Dictionary<KingdomVariable, int>();
        private readonly List<string> _consequences = new List<string>();

        public IReadOnlyDictionary<KingdomVariable, int> NetDeltas => _netDeltas;
        public IReadOnlyList<string> Consequences => _consequences;

        private void OnEnable()
        {
            if (eventManager != null)
            {
                eventManager.ChoiceResolved += OnChoiceResolved;
            }
        }

        private void OnDisable()
        {
            if (eventManager != null)
            {
                eventManager.ChoiceResolved -= OnChoiceResolved;
            }
        }

        public void ResetDay()
        {
            _netDeltas.Clear();
            _consequences.Clear();
        }

        private void OnChoiceResolved(EventDefinitionSO eventDefinition, DecisionChoice choice)
        {
            if (!string.IsNullOrEmpty(choice.consequenceText))
            {
                _consequences.Add(choice.consequenceText);
            }

            if (choice.effects == null)
            {
                return;
            }

            foreach (KingdomEffect effect in choice.effects)
            {
                _netDeltas.TryGetValue(effect.variable, out int current);
                _netDeltas[effect.variable] = current + effect.delta;
            }
        }
    }
}
