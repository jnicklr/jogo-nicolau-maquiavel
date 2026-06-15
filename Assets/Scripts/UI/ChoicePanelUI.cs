using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThePrince.UI
{
    /// <summary>
    /// Painel de escolhas: título, pergunta e até 4 botões.
    /// Trava após o primeiro clique para impedir dupla confirmação.
    /// </summary>
    public class ChoicePanelUI : MonoBehaviour
    {
        public TMP_Text titleText;
        public TMP_Text questionText;
        public Button[] choiceButtons;
        public TMP_Text[] choiceLabels;

        private Action<int> _onChosen;
        private bool _locked;
        private bool _listenersWired;

        private void Awake()
        {
            WireListeners();
        }

        public void Show(string title, string question, IReadOnlyList<string> labels, Action<int> onChosen)
        {
            _onChosen = onChosen;
            _locked = false;
            titleText.text = title;
            questionText.text = question;

            for (int i = 0; i < choiceButtons.Length; i++)
            {
                bool active = labels != null && i < labels.Count;
                choiceButtons[i].gameObject.SetActive(active);
                if (active)
                {
                    choiceLabels[i].text = labels[i];
                    choiceButtons[i].interactable = true;
                }
            }

            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void WireListeners()
        {
            if (_listenersWired)
            {
                return;
            }

            _listenersWired = true;
            for (int i = 0; i < choiceButtons.Length; i++)
            {
                int index = i;
                choiceButtons[i].onClick.AddListener(() => OnChoiceClicked(index));
            }
        }

        private void OnChoiceClicked(int index)
        {
            if (_locked)
            {
                return;
            }

            _locked = true;
            foreach (Button button in choiceButtons)
            {
                button.interactable = false;
            }

            Action<int> callback = _onChosen;
            _onChosen = null;
            callback?.Invoke(index);
        }
    }
}
