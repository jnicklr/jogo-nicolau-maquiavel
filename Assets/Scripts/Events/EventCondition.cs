using System;
using System.Collections.Generic;
using UnityEngine;
using ThePrince.Kingdom;

namespace ThePrince.Events
{
    /// <summary>
    /// Condição sobre uma variável do reino (faixa inclusiva min..max).
    /// Usada por eventos variantes e por definições de final.
    /// </summary>
    [Serializable]
    public class EventCondition
    {
        public KingdomVariable variable;

        [Range(0, 100)]
        public int minValue = 0;

        [Range(0, 100)]
        public int maxValue = 100;

        public bool IsMet(KingdomStateManager state)
        {
            int value = state.GetValue(variable);
            return value >= minValue && value <= maxValue;
        }

        /// <summary>Lista vazia ou nula conta como "sempre verdadeiro".</summary>
        public static bool AllMet(KingdomStateManager state, IReadOnlyList<EventCondition> conditions)
        {
            if (conditions == null)
            {
                return true;
            }

            for (int i = 0; i < conditions.Count; i++)
            {
                if (conditions[i] != null && !conditions[i].IsMet(state))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
