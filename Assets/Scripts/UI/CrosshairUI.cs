using UnityEngine;

namespace ThePrince.UI
{
    /// <summary>
    /// Retícula central, visível apenas durante a exploração.
    /// </summary>
    public class CrosshairUI : MonoBehaviour
    {
        public CanvasGroup group;
        public float visibleAlpha = 0.8f;

        public void SetVisible(bool visible)
        {
            group.alpha = visible ? visibleAlpha : 0f;
        }
    }
}
