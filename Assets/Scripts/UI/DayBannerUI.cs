using System.Collections;
using TMPro;
using UnityEngine;

namespace ThePrince.UI
{
    /// <summary>
    /// Banner central exibido no início de cada dia ("Dia 1 — O Primeiro Teste").
    /// </summary>
    public class DayBannerUI : MonoBehaviour
    {
        public TMP_Text bannerText;
        public CanvasGroup group;
        public float fadeDuration = 0.8f;
        public float holdDuration = 2.4f;

        public void ShowBanner(string text)
        {
            bannerText.text = text;
            StopAllCoroutines();
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(BannerRoutine());
            }
        }

        private IEnumerator BannerRoutine()
        {
            yield return Fade(0f, 1f);
            yield return new WaitForSeconds(holdDuration);
            yield return Fade(1f, 0f);
        }

        private IEnumerator Fade(float from, float to)
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                group.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / fadeDuration));
                yield return null;
            }

            group.alpha = to;
        }
    }
}
