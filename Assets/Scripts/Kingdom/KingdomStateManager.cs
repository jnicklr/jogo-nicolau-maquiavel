using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThePrince.Kingdom
{
    /// <summary>
    /// Fonte única da verdade para o estado do principado.
    /// Somente sistemas de regra de negócio (EventManager) devem escrever aqui;
    /// a UI apenas lê valores e reage ao evento VariableChanged.
    /// </summary>
    public class KingdomStateManager : MonoBehaviour
    {
        public const int MinValue = 0;
        public const int MaxValue = 100;

        /// <summary>(variável, valor antigo, valor novo) — disparado apenas quando o valor muda.</summary>
        public event Action<KingdomVariable, int, int> VariableChanged;

        private Dictionary<KingdomVariable, int> _values;

        private void Awake()
        {
            EnsureInitialized();
        }

        public int GetValue(KingdomVariable variable)
        {
            EnsureInitialized();
            return _values[variable];
        }

        public void ApplyEffects(IEnumerable<KingdomEffect> effects)
        {
            if (effects == null)
            {
                return;
            }

            foreach (KingdomEffect effect in effects)
            {
                ApplyEffect(effect);
            }
        }

        public void ApplyEffect(KingdomEffect effect)
        {
            if (effect == null)
            {
                return;
            }

            EnsureInitialized();

            int oldValue = _values[effect.variable];
            int newValue = Mathf.Clamp(oldValue + effect.delta, MinValue, MaxValue);
            if (newValue == oldValue)
            {
                return;
            }

            _values[effect.variable] = newValue;
            VariableChanged?.Invoke(effect.variable, oldValue, newValue);
        }

        /// <summary>Valores iniciais definidos no GDD.</summary>
        public static int GetInitialValue(KingdomVariable variable)
        {
            switch (variable)
            {
                case KingdomVariable.Loyalty: return 55;
                case KingdomVariable.PoliticalSupport: return 50;
                case KingdomVariable.PopularSupport: return 45;
                case KingdomVariable.Fear: return 30;
                case KingdomVariable.Reputation: return 50;
                case KingdomVariable.Wealth: return 50;
                case KingdomVariable.MilitaryStrength: return 45;
                case KingdomVariable.Stability: return 60;
                default: return 50;
            }
        }

        /// <summary>Nome de exibição em português (conteúdo narrativo é sempre PT).</summary>
        public static string GetDisplayName(KingdomVariable variable)
        {
            switch (variable)
            {
                case KingdomVariable.Loyalty: return "Lealdade";
                case KingdomVariable.PoliticalSupport: return "Apoio Político";
                case KingdomVariable.PopularSupport: return "Apoio Popular";
                case KingdomVariable.Fear: return "Medo";
                case KingdomVariable.Reputation: return "Reputação";
                case KingdomVariable.Wealth: return "Riqueza";
                case KingdomVariable.MilitaryStrength: return "Força Militar";
                case KingdomVariable.Stability: return "Estabilidade";
                default: return variable.ToString();
            }
        }

        private void EnsureInitialized()
        {
            if (_values != null)
            {
                return;
            }

            _values = new Dictionary<KingdomVariable, int>();
            foreach (KingdomVariable variable in Enum.GetValues(typeof(KingdomVariable)))
            {
                _values[variable] = GetInitialValue(variable);
            }
        }
    }
}
