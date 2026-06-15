using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ThePrince.Endings;
using ThePrince.Kingdom;

namespace ThePrince.UI
{
    /// <summary>
    /// Tela de final de jogo (derrota ou final de campanha): título, narrativa,
    /// valores finais do principado e botão que segue para os créditos.
    /// </summary>
    public class EndingUI : MonoBehaviour
    {
        public TMP_Text titleText;
        public TMP_Text narrativeText;
        public TMP_Text finalValuesText;
        public Button restartButton;

        private Action _onContinue;
        private bool _listenerWired;

        private void Awake()
        {
            if (!_listenerWired)
            {
                _listenerWired = true;
                restartButton.onClick.AddListener(HandleContinue);
            }
        }

        public void Show(EndingDefinitionSO ending, KingdomStateManager state, Action onContinue)
        {
            _onContinue = onContinue;
            titleText.text = ending != null ? ending.title : "Fim";
            narrativeText.text = ending != null ? ending.narrative : string.Empty;
            finalValuesText.text = BuildFinalValues(state);
            gameObject.SetActive(true);
        }

        private static string BuildFinalValues(KingdomStateManager state)
        {
            if (state == null)
            {
                return string.Empty;
            }

            var parts = new List<string>();
            foreach (KingdomVariable variable in Enum.GetValues(typeof(KingdomVariable)))
            {
                parts.Add($"{KingdomStateManager.GetDisplayName(variable)} {state.GetValue(variable)}");
            }

            return string.Join("   ·   ", parts);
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
