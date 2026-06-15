using System;
using UnityEngine;

namespace ThePrince.Interaction
{
    /// <summary>
    /// Algo com que o jogador pode interagir mirando e pressionando E (ou clicando).
    /// Requer um Collider no mesmo GameObject ou em um filho.
    /// </summary>
    public class Interactable : MonoBehaviour
    {
        [TextArea(1, 2)]
        public string promptText = "Interagir";

        public bool CanInteract { get; set; } = true;

        public event Action<Interactable> Interacted;

        public virtual string GetPrompt()
        {
            return promptText;
        }

        public void Interact()
        {
            if (!CanInteract)
            {
                return;
            }

            OnInteract();
            Interacted?.Invoke(this);
        }

        protected virtual void OnInteract()
        {
        }
    }
}
