using UnityEngine;
using ThePrince.UI;

namespace ThePrince.Interaction
{
    /// <summary>
    /// A mesa de planejamento: acesso diegético às variáveis do principado
    /// (há também a tecla M / botão do HUD). Abre/fecha o painel; o que foi
    /// aberto pela mesa fecha sozinho se o jogador se afastar.
    /// </summary>
    public class PlanningBoardInteractable : Interactable
    {
        public VariablesPanelUI variablesPanel;
        public Transform player;
        public float maxUseDistance = 4.5f;

        public bool IsOpen => variablesPanel != null && variablesPanel.IsOpen;

        private bool _openedHere;

        public override string GetPrompt()
        {
            return IsOpen ? "Fechar o mapa do principado" : "Consultar o mapa do principado";
        }

        protected override void OnInteract()
        {
            SetOpen(!IsOpen);
        }

        public void SetOpen(bool open)
        {
            _openedHere = open;
            if (variablesPanel != null)
            {
                if (open)
                {
                    variablesPanel.Open();
                }
                else
                {
                    variablesPanel.Close();
                }
            }
        }

        private void Update()
        {
            if (!IsOpen)
            {
                _openedHere = false;
                return;
            }

            if (_openedHere && player != null &&
                Vector3.Distance(player.position, transform.position) > maxUseDistance)
            {
                SetOpen(false);
            }
        }
    }
}
