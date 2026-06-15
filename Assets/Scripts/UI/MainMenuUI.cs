using System;
using UnityEngine;
using UnityEngine.UI;

namespace ThePrince.UI
{
    /// <summary>
    /// Tela inicial medieval exibida sobre uma vista cênica do salão do trono:
    /// título, subtítulo, Jogar e Sair. Apenas apresentação — o GameFlowManager
    /// decide o que acontece ao jogar.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        public Button playButton;
        public Button quitButton;

        private Action _onPlay;
        private bool _listenersWired;

        private void Awake()
        {
            if (_listenersWired)
            {
                return;
            }

            _listenersWired = true;
            playButton.onClick.AddListener(HandlePlay);
            if (quitButton != null)
            {
                quitButton.onClick.AddListener(HandleQuit);
            }
        }

        public void Show(Action onPlay)
        {
            _onPlay = onPlay;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void HandlePlay()
        {
            Action callback = _onPlay;
            _onPlay = null;
            callback?.Invoke();
        }

        private static void HandleQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
