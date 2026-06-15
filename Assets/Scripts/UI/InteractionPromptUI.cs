using TMPro;
using UnityEngine;

namespace ThePrince.UI
{
    /// <summary>
    /// Prompt de interação no centro-inferior da tela ("[E] Falar com Vittore").
    /// </summary>
    public class InteractionPromptUI : MonoBehaviour
    {
        public TMP_Text promptText;
        public CanvasGroup group;

        public void Show(string text)
        {
            string formatted = "[E]  " + text;
            if (promptText.text != formatted)
            {
                promptText.text = formatted;
            }

            group.alpha = 1f;
        }

        public void Hide()
        {
            group.alpha = 0f;
        }
    }
}
