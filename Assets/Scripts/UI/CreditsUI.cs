using System;
using System.Collections;
using UnityEngine;

namespace ThePrince.UI
{
    /// <summary>
    /// Créditos finais: o conteúdo rola de baixo para cima sobre um fundo escuro.
    /// Clique ou Esc pulam a rolagem. Ao terminar, devolve o controle ao
    /// GameFlowManager (que retorna ao menu inicial).
    /// </summary>
    public class CreditsUI : MonoBehaviour
    {
        public RectTransform content;
        public float scrollSpeed = 80f;
        public float endPadding = 220f;
        public float startDelay = 0.8f;

        private Action _onFinished;
        private Coroutine _scrollRoutine;

        public void Show(Action onFinished)
        {
            _onFinished = onFinished;
            gameObject.SetActive(true);

            if (_scrollRoutine != null)
            {
                StopCoroutine(_scrollRoutine);
            }

            _scrollRoutine = StartCoroutine(ScrollRoutine());
        }

        private IEnumerator ScrollRoutine()
        {
            // Garante que o ContentSizeFitter já calculou a altura real do conteúdo.
            yield return null;
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(content);

            // O pivô do conteúdo fica na base: começa com o topo na borda inferior
            // da tela e termina com a base acima da borda superior.
            float screenHeight = ((RectTransform)content.parent).rect.height;
            content.anchoredPosition = new Vector2(0f, -content.rect.height);
            yield return new WaitForSeconds(startDelay);

            float target = screenHeight + endPadding;
            while (content.anchoredPosition.y < target)
            {
                if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Escape))
                {
                    break;
                }

                content.anchoredPosition += Vector2.up * (scrollSpeed * Time.deltaTime);
                yield return null;
            }

            Finish();
        }

        private void Finish()
        {
            _scrollRoutine = null;
            gameObject.SetActive(false);
            Action callback = _onFinished;
            _onFinished = null;
            callback?.Invoke();
        }
    }
}
