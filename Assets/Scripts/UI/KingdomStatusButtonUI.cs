using UnityEngine;
using UnityEngine.UI;

namespace ThePrince.UI
{
    /// <summary>
    /// Acesso permanente ao painel do principado: botão discreto no HUD e a
    /// tecla M (o caminho primário durante a exploração, quando o cursor está
    /// travado). A mesa de planejamento continua funcionando como acesso diegético.
    /// </summary>
    public class KingdomStatusButtonUI : MonoBehaviour
    {
        public VariablesPanelUI panel;
        public Button button;
        public CanvasGroup group;
        public KeyCode toggleKey = KeyCode.M;

        private bool _listenerWired;

        private void Awake()
        {
            if (!_listenerWired && button != null)
            {
                _listenerWired = true;
                button.onClick.AddListener(Toggle);
            }
        }

        private void Update()
        {
            if (group.alpha > 0.5f && Input.GetKeyDown(toggleKey))
            {
                Toggle();
            }
        }

        public void SetVisible(bool visible)
        {
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;

            if (!visible && panel != null && panel.IsOpen)
            {
                panel.Close();
            }
        }

        private void Toggle()
        {
            if (panel != null)
            {
                panel.Toggle();
            }
        }
    }
}
