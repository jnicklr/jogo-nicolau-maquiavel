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
    /// Painel de consequência exibido após uma decisão: frase narrativa +
    /// resumo colorido dos deltas aplicados + botão de continuar.
    /// </summary>
    public class ConsequenceUI : MonoBehaviour
    {
        public TMP_Text consequenceText;
        public TMP_Text deltaSummaryText;
        public Button continueButton;

        private Action _onDismissed;
        private bool _listenerWired;

        private void Awake()
        {
            if (!_listenerWired)
            {
                _listenerWired = true;
                continueButton.onClick.AddListener(Dismiss);
            }
        }

        public void Show(string narrative, IReadOnlyList<KingdomEffect> effects, Action onDismissed)
        {
            _onDismissed = onDismissed;
            consequenceText.text = narrative;
            deltaSummaryText.text = BuildSummary(effects);
            gameObject.SetActive(true);
        }

        private static string BuildSummary(IReadOnlyList<KingdomEffect> effects)
        {
            if (effects == null || effects.Count == 0)
            {
                return string.Empty;
            }

            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < effects.Count; i++)
            {
                builder.Append(KingdomUiText.FormatDelta(effects[i].variable, effects[i].delta));
                if (i < effects.Count - 1)
                {
                    builder.Append('\n');
                }
            }

            return builder.ToString();
        }

        private void Dismiss()
        {
            gameObject.SetActive(false);
            Action callback = _onDismissed;
            _onDismissed = null;
            callback?.Invoke();
        }
    }
}
