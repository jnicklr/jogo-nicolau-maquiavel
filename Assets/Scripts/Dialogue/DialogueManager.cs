using System;
using System.Collections.Generic;
using UnityEngine;
using ThePrince.UI;

namespace ThePrince.Dialogue
{
    /// <summary>
    /// Controla sequências de falas: avanço por clique/Espaço/Enter.
    /// Clique durante o typewriter completa a linha; com a linha completa, avança.
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        public DialoguePanelUI dialoguePanel;

        public bool IsPlaying { get; private set; }

        private IReadOnlyList<DialogueLine> _lines;
        private int _lineIndex;
        private Action _onComplete;
        private int _startFrame;

        public void PlaySequence(IReadOnlyList<DialogueLine> lines, Action onComplete)
        {
            if (lines == null || lines.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }

            _lines = lines;
            _lineIndex = 0;
            _onComplete = onComplete;
            _startFrame = Time.frameCount;
            IsPlaying = true;

            dialoguePanel.Show();
            dialoguePanel.ShowLine(lines[0]);
        }

        private void Update()
        {
            if (!IsPlaying)
            {
                return;
            }

            // Ignora o clique que iniciou a sequência neste mesmo frame.
            if (Time.frameCount == _startFrame)
            {
                return;
            }

            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                if (dialoguePanel.IsTyping)
                {
                    dialoguePanel.CompleteLine();
                }
                else
                {
                    AdvanceLine();
                }
            }
        }

        private void AdvanceLine()
        {
            _lineIndex++;
            if (_lineIndex >= _lines.Count)
            {
                Finish();
            }
            else
            {
                dialoguePanel.ShowLine(_lines[_lineIndex]);
            }
        }

        private void Finish()
        {
            IsPlaying = false;
            dialoguePanel.Hide();

            Action callback = _onComplete;
            _onComplete = null;
            callback?.Invoke();
        }
    }
}
