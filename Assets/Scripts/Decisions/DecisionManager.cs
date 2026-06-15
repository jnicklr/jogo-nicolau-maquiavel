using System;
using UnityEngine;
using ThePrince.Events;
using ThePrince.UI;

namespace ThePrince.Decisions
{
    /// <summary>
    /// Apresenta as opções de um evento ao jogador e encaminha a escolha ao EventManager.
    /// </summary>
    public class DecisionManager : MonoBehaviour
    {
        public EventManager eventManager;
        public ChoicePanelUI choicePanel;

        public void Present(EventDefinitionSO eventDefinition, Action<ChoiceResult> onResolved)
        {
            if (eventDefinition == null || eventDefinition.choices == null || eventDefinition.choices.Length == 0)
            {
                Debug.LogError("DecisionManager: evento sem escolhas.");
                onResolved?.Invoke(null);
                return;
            }

            string[] labels = new string[eventDefinition.choices.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i] = eventDefinition.choices[i].label;
            }

            choicePanel.Show(eventDefinition.title, eventDefinition.questionText, labels, choiceIndex =>
            {
                ChoiceResult result = eventManager.ResolveChoice(eventDefinition, choiceIndex);
                choicePanel.Hide();
                onResolved?.Invoke(result);
            });
        }
    }
}
