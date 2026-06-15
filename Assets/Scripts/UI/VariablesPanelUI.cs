using UnityEngine;
using ThePrince.Kingdom;

namespace ThePrince.UI
{
    /// <summary>
    /// Painel com as 8 variáveis do principado. Oculto por padrão — é aberto
    /// pela mesa de planejamento, pela tecla M ou pelo botão do HUD. Reage ao
    /// evento VariableChanged do KingdomStateManager — nunca escreve no estado.
    /// </summary>
    public class VariablesPanelUI : MonoBehaviour
    {
        public KingdomStateManager kingdomState;
        public VariableRowUI[] rows;

        public bool IsOpen => gameObject.activeSelf;

        public void Open()
        {
            gameObject.SetActive(true);
            RefreshAll();
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }

        public void Toggle()
        {
            if (IsOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }

        private void OnEnable()
        {
            if (kingdomState != null)
            {
                kingdomState.VariableChanged += OnVariableChanged;
            }
        }

        private void OnDisable()
        {
            if (kingdomState != null)
            {
                kingdomState.VariableChanged -= OnVariableChanged;
            }
        }

        public void RefreshAll()
        {
            if (kingdomState == null || rows == null)
            {
                return;
            }

            foreach (VariableRowUI row in rows)
            {
                row.labelText.text = KingdomStateManager.GetDisplayName(row.variable);
                row.SetValueImmediate(kingdomState.GetValue(row.variable));
            }
        }

        private void OnVariableChanged(KingdomVariable variable, int oldValue, int newValue)
        {
            foreach (VariableRowUI row in rows)
            {
                if (row.variable == variable)
                {
                    row.SetValue(oldValue, newValue);
                    return;
                }
            }
        }
    }
}
