using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ThePrince.Kingdom;

namespace ThePrince.UI
{
    /// <summary>
    /// Resumo exibido ao dormir: as consequências do dia e os deltas líquidos.
    /// </summary>
    public class DaySummaryUI : MonoBehaviour
    {
        public TMP_Text titleText;
        public TMP_Text consequencesText;
        public TMP_Text deltasText;
        public Button continueButton;

        private Action _onContinue;
        private bool _listenerWired;

        private void Awake()
        {
            if (!_listenerWired)
            {
                _listenerWired = true;
                continueButton.onClick.AddListener(HandleContinue);
            }
        }

        public void Show(int dayNumber, string dayTitle, IReadOnlyList<string> consequences,
            IReadOnlyDictionary<KingdomVariable, int> netDeltas, Action onContinue)
        {
            _onContinue = onContinue;
            titleText.text = $"Fim do Dia {dayNumber} — {dayTitle}";
            consequencesText.text = BuildConsequences(consequences);
            deltasText.text = BuildDeltas(netDeltas);
            gameObject.SetActive(true);
        }

        private static string BuildConsequences(IReadOnlyList<string> consequences)
        {
            if (consequences == null || consequences.Count == 0)
            {
                return "O dia passou sem decisões registradas.";
            }

            var builder = new StringBuilder("O cronista registra:\n");
            foreach (string entry in consequences)
            {
                builder.Append("\n•  ").Append(entry);
            }

            return builder.ToString();
        }

        private static string BuildDeltas(IReadOnlyDictionary<KingdomVariable, int> netDeltas)
        {
            if (netDeltas == null || netDeltas.Count == 0)
            {
                return string.Empty;
            }

            var parts = new List<string>();
            foreach (KingdomVariable variable in Enum.GetValues(typeof(KingdomVariable)))
            {
                if (netDeltas.TryGetValue(variable, out int delta) && delta != 0)
                {
                    parts.Add(KingdomUiText.FormatDelta(variable, delta));
                }
            }

            return string.Join("   ", parts);
        }

        private void HandleContinue()
        {
            gameObject.SetActive(false);
            Action callback = _onContinue;
            _onContinue = null;
            callback?.Invoke();
        }
    }
}
