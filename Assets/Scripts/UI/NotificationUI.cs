using System.Collections;
using TMPro;
using UnityEngine;

namespace ThePrince.UI
{
    /// <summary>
    /// Notificação do canto superior direito (ex.: "Clique no mensageiro para conversar").
    /// O GameObject permanece ativo; a visibilidade é controlada por CanvasGroup.
    /// </summary>
    public class NotificationUI : MonoBehaviour
    {
        public TMP_Text messageText;
        public CanvasGroup group;
        public float fadeDuration = 0.35f;

        private Coroutine _fadeRoutine;
        private Coroutine _autoHideRoutine;

        public void Show(string message, float autoHideSeconds = 0f)
        {
            messageText.text = message;
            StartFade(1f);

            if (_autoHideRoutine != null)
            {
                StopCoroutine(_autoHideRoutine);
                _autoHideRoutine = null;
            }

            if (autoHideSeconds > 0f && gameObject.activeInHierarchy)
            {
                _autoHideRoutine = StartCoroutine(AutoHideRoutine(autoHideSeconds));
            }
        }

        public void Hide()
        {
            if (_autoHideRoutine != null)
            {
                StopCoroutine(_autoHideRoutine);
                _autoHideRoutine = null;
            }

            StartFade(0f);
        }

        private IEnumerator AutoHideRoutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            _autoHideRoutine = null;
            StartFade(0f);
        }

        private void StartFade(float targetAlpha)
        {
            if (_fadeRoutine != null)
            {
                StopCoroutine(_fadeRoutine);
                _fadeRoutine = null;
            }

            if (!gameObject.activeInHierarchy)
            {
                group.alpha = targetAlpha;
                return;
            }

            _fadeRoutine = StartCoroutine(FadeRoutine(targetAlpha));
        }

        private IEnumerator FadeRoutine(float targetAlpha)
        {
            float startAlpha = group.alpha;
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                group.alpha = Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(elapsed / fadeDuration));
                yield return null;
            }

            group.alpha = targetAlpha;
            _fadeRoutine = null;
        }
    }
}
