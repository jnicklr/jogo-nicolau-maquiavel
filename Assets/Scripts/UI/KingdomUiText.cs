using UnityEngine;
using ThePrince.Kingdom;

namespace ThePrince.UI
{
    /// <summary>
    /// Formatação compartilhada de texto da UI (rich text colorido para deltas).
    /// </summary>
    public static class KingdomUiText
    {
        public const string IncreaseHex = "#7CCB72";
        public const string DecreaseHex = "#D9646A";

        public static string FormatDelta(KingdomVariable variable, int delta)
        {
            string hex = delta >= 0 ? IncreaseHex : DecreaseHex;
            string sign = delta >= 0 ? "+" : "-";
            return $"<color={hex}>{sign}{Mathf.Abs(delta)} {KingdomStateManager.GetDisplayName(variable)}</color>";
        }
    }
}
