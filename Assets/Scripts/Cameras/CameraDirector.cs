using System;
using System.Collections;
using UnityEngine;

namespace ThePrince.Cameras
{
    /// <summary>
    /// Dirige a única câmera do jogo (sem Cinemachine): segue a cabeça do jogador
    /// durante a exploração e transiciona suavemente para anchors nas audiências.
    /// </summary>
    public class CameraDirector : MonoBehaviour
    {
        public Camera gameCamera;
        public Transform wideIntroAnchor;
        public Transform messengerFrontAnchor;
        public Transform introDollyStartAnchor;
        public Transform introDollyEndAnchor;
        public Transform menuViewAnchor;
        public Transform followTarget;
        public float transitionDuration = 1.5f;

        public bool IsTransitioning { get; private set; }
        public bool IsFollowing { get; private set; }

        private Coroutine _transitionRoutine;

        public void SnapTo(Transform anchor)
        {
            StopTransition();
            IsFollowing = false;
            gameCamera.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
        }

        /// <summary>Passa a copiar a pose do followTarget (cabeça do jogador) a cada frame.</summary>
        public void FollowPlayer()
        {
            StopTransition();
            IsFollowing = true;
        }

        public void TransitionToAnchor(Transform anchor, Action onComplete)
        {
            IsFollowing = false;
            StopTransition();
            _transitionRoutine = StartCoroutine(TransitionRoutine(anchor, transitionDuration, onComplete));
        }

        /// <summary>Movimento cinematográfico lento entre dois anchors (ex.: dolly da porta ao trono).</summary>
        public void PlayDolly(Transform from, Transform to, float duration, Action onComplete)
        {
            IsFollowing = false;
            StopTransition();
            gameCamera.transform.SetPositionAndRotation(from.position, from.rotation);
            _transitionRoutine = StartCoroutine(TransitionRoutine(to, duration, onComplete));
        }

        /// <summary>Volta suavemente para a visão do jogador e retoma o follow.</summary>
        public void TransitionToPlayer(Action onComplete)
        {
            IsFollowing = false;
            StopTransition();
            _transitionRoutine = StartCoroutine(TransitionRoutine(followTarget, transitionDuration, () =>
            {
                IsFollowing = true;
                onComplete?.Invoke();
            }));
        }

        private void LateUpdate()
        {
            if (IsFollowing && followTarget != null)
            {
                gameCamera.transform.SetPositionAndRotation(followTarget.position, followTarget.rotation);
            }
        }

        private void StopTransition()
        {
            if (_transitionRoutine != null)
            {
                StopCoroutine(_transitionRoutine);
                _transitionRoutine = null;
            }

            IsTransitioning = false;
        }

        private IEnumerator TransitionRoutine(Transform anchor, float requestedDuration, Action onComplete)
        {
            IsTransitioning = true;

            Vector3 startPosition = gameCamera.transform.position;
            Quaternion startRotation = gameCamera.transform.rotation;
            float elapsed = 0f;
            float duration = Mathf.Max(0.01f, requestedDuration);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                gameCamera.transform.SetPositionAndRotation(
                    Vector3.Lerp(startPosition, anchor.position, t),
                    Quaternion.Slerp(startRotation, anchor.rotation, t));
                yield return null;
            }

            gameCamera.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
            IsTransitioning = false;
            _transitionRoutine = null;
            onComplete?.Invoke();
        }
    }
}
