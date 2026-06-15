using UnityEngine;
using ThePrince.Interaction;
using ThePrince.UI;

namespace ThePrince.Player
{
    /// <summary>
    /// Raycast do centro da tela durante a exploração: destaca o Interactable
    /// na mira, mostra o prompt e dispara com E ou clique esquerdo.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        public Camera viewCamera;
        public PlayerController playerController;
        public InteractionPromptUI promptUI;
        public float range = 3.5f;

        public Interactable CurrentTarget { get; private set; }

        private void Update()
        {
            if (viewCamera == null || playerController == null || !playerController.ControlEnabled)
            {
                SetTarget(null);
                return;
            }

            Interactable target = null;
            Ray ray = viewCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, range))
            {
                Interactable candidate = hit.collider.GetComponentInParent<Interactable>();
                if (candidate != null && candidate.CanInteract)
                {
                    target = candidate;
                }
            }

            SetTarget(target);

            if (CurrentTarget != null &&
                (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0)))
            {
                CurrentTarget.Interact();
            }
        }

        private void SetTarget(Interactable target)
        {
            CurrentTarget = target;
            if (promptUI == null)
            {
                return;
            }

            if (target != null)
            {
                // GetPrompt pode mudar (ex.: cama liberada) — atualiza todo frame.
                promptUI.Show(target.GetPrompt());
            }
            else
            {
                promptUI.Hide();
            }
        }
    }
}
