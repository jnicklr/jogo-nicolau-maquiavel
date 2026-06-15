using System;
using System.Collections;
using UnityEngine;

namespace ThePrince.UI
{
    /// <summary>
    /// Cortina preta fullscreen no topo do Canvas, usada nas transições de
    /// dormir/acordar, menu e créditos. Bloqueia cliques enquanto visível.
    /// </summary>
    public class ScreenFaderUI : MonoBehaviour
    {
        public CanvasGroup group;

        public bool IsFading { get; private set; }

        private Coroutine _fadeRoutine;

        /// <summary>Escurece a tela gradualmente.</summary>
        public void FadeOut(float duration, Action onComplete = null)
        {
            StartFade(1f, duration, onComplete);
        }

        /// <summary>Revela a cena gradualmente.</summary>
        public void FadeIn(float duration, Action onComplete = null)
        {
            StartFade(0f, duration, onComplete);
        }

        /// <summary>Corta direto para preto total (true) ou tela limpa (false).</summary>
        public void SetBlack(bool black)
        {
            StopFade();
            ApplyAlpha(black ? 1f : 0f);
        }

        private void StartFade(float targetAlpha, float duration, Action onComplete)
        {
            StopFade();
            _fadeRoutine = StartCoroutine(FadeRoutine(targetAlpha, duration, onComplete));
        }

        private void StopFade()
        {
            if (_fadeRoutine != null)
            {
                StopCoroutine(_fadeRoutine);
                _fadeRoutine = null;
            }

            IsFading = false;
        }

        private IEnumerator FadeRoutine(float targetAlpha, float duration, Action onComplete)
        {
            IsFading = true;
            float startAlpha = group.alpha;
            float elapsed = 0f;
            duration = Mathf.Max(0.01f, duration);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                ApplyAlpha(Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(elapsed / duration)));
                yield return null;
            }

            ApplyAlpha(targetAlpha);
            IsFading = false;
            _fadeRoutine = null;
            onComplete?.Invoke();
        }

        private void ApplyAlpha(float alpha)
        {
            group.alpha = alpha;
            group.blocksRaycasts = alpha > 0.001f;
        }
    }
}
