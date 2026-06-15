using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ThePrince.Dialogue;

namespace ThePrince.UI
{
    /// <summary>
    /// Caixa de diálogo estilo RPG: retrato 2D do falante, nome, texto com efeito
    /// typewriter e indicador de "continuar". Apenas apresentação — o fluxo é do
    /// DialogueManager.
    /// </summary>
    public class DialoguePanelUI : MonoBehaviour
    {
        public TMP_Text speakerNameText;
        public TMP_Text bodyText;
        public TMP_Text continueIndicator;
        public Image portraitImage;
        public GameObject portraitFrame;
        public float charactersPerSecond = 40f;

        public bool IsTyping { get; private set; }

        private Coroutine _typingRoutine;
        private Coroutine _blinkRoutine;

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            IsTyping = false;
            _typingRoutine = null;
            _blinkRoutine = null;
            gameObject.SetActive(false);
        }

        public void ShowLine(DialogueLine line)
        {
            speakerNameText.text = line.speakerName;
            UpdatePortrait(line);
            bodyText.text = line.text;
            bodyText.maxVisibleCharacters = 0;
            SetIndicatorVisible(false);

            if (_typingRoutine != null)
            {
                StopCoroutine(_typingRoutine);
            }

            _typingRoutine = StartCoroutine(TypeRoutine());
        }

        private void UpdatePortrait(DialogueLine line)
        {
            if (portraitFrame == null || portraitImage == null)
            {
                return;
            }

            Sprite sprite = line.speaker != null ? line.speaker.portrait : null;
            portraitFrame.SetActive(sprite != null);
            portraitImage.sprite = sprite;
        }

        /// <summary>Pula o typewriter e revela a linha inteira.</summary>
        public void CompleteLine()
        {
            if (_typingRoutine != null)
            {
                StopCoroutine(_typingRoutine);
                _typingRoutine = null;
            }

            FinishTyping();
        }

        private IEnumerator TypeRoutine()
        {
            IsTyping = true;
            bodyText.ForceMeshUpdate();
            int totalCharacters = bodyText.textInfo.characterCount;
            float visible = 0f;

            while (Mathf.FloorToInt(visible) < totalCharacters)
            {
                visible += Time.deltaTime * Mathf.Max(1f, charactersPerSecond);
                bodyText.maxVisibleCharacters = Mathf.Min(totalCharacters, Mathf.FloorToInt(visible));
                yield return null;
            }

            _typingRoutine = null;
            FinishTyping();
        }

        private void FinishTyping()
        {
            bodyText.maxVisibleCharacters = int.MaxValue;
            IsTyping = false;
            SetIndicatorVisible(true);
        }

        private void SetIndicatorVisible(bool visible)
        {
            if (continueIndicator == null)
            {
                return;
            }

            if (_blinkRoutine != null)
            {
                StopCoroutine(_blinkRoutine);
                _blinkRoutine = null;
            }

            continueIndicator.gameObject.SetActive(visible);
            if (visible && gameObject.activeInHierarchy)
            {
                _blinkRoutine = StartCoroutine(BlinkRoutine());
            }
        }

        private IEnumerator BlinkRoutine()
        {
            Color baseColor = continueIndicator.color;
            float t = 0f;
            while (true)
            {
                t += Time.deltaTime;
                float alpha = Mathf.Lerp(0.25f, 1f, (Mathf.Sin(t * 4f) + 1f) * 0.5f);
                continueIndicator.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
                yield return null;
            }
        }
    }
}
