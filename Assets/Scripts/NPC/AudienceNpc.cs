using System;
using UnityEngine;

namespace ThePrince.NPC
{
    /// <summary>
    /// NPC de audiência: entra pela porta seguindo waypoints, vira-se para o trono
    /// e espera; ao final da audiência, refaz o caminho e é destruído.
    /// Movimento simples por script (sem NavMesh, conforme decisão técnica).
    /// </summary>
    public class AudienceNpc : MonoBehaviour
    {
        public float moveSpeed = 1.7f;
        public float turnSpeed = 360f;

        public event Action Arrived;
        public event Action Departed;

        public bool HasArrived { get; private set; }

        private enum Mode
        {
            Idle,
            Entering,
            Facing,
            Leaving
        }

        private Mode _mode = Mode.Idle;
        private Vector3[] _path;
        private int _pathIndex;
        private Transform _faceTarget;
        private Animator _animator;

        /// <summary>Animator da animação de caminhada (opcional; null se usando o visual procedural).</summary>
        public void SetAnimator(Animator animator)
        {
            _animator = animator;
        }

        public void Enter(Vector3[] waypoints, Transform faceTarget)
        {
            _path = waypoints;
            _pathIndex = 0;
            _faceTarget = faceTarget;
            _mode = waypoints != null && waypoints.Length > 0 ? Mode.Entering : Mode.Facing;
        }

        public void Leave(Vector3[] waypoints)
        {
            _path = waypoints;
            _pathIndex = 0;
            HasArrived = false;
            _mode = Mode.Leaving;
        }

        private void Update()
        {
            switch (_mode)
            {
                case Mode.Entering:
                case Mode.Leaving:
                    WalkStep();
                    break;
                case Mode.Facing:
                    FaceStep();
                    break;
            }

            UpdateAnimator();
        }

        // Anda só nos modos de deslocamento; parado, congela a animação (só há clipe de walk).
        private void UpdateAnimator()
        {
            if (_animator == null)
            {
                return;
            }

            bool walking = _mode == Mode.Entering || _mode == Mode.Leaving;
            _animator.speed = walking ? 1f : 0f;
        }

        private void WalkStep()
        {
            if (_path == null || _pathIndex >= _path.Length)
            {
                FinishWalk();
                return;
            }

            Vector3 target = _path[_pathIndex];
            target.y = transform.position.y;

            Vector3 toTarget = target - transform.position;
            if (toTarget.sqrMagnitude > 0.0025f)
            {
                Quaternion lookRotation = Quaternion.LookRotation(toTarget.normalized);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, turnSpeed * Time.deltaTime);
            }

            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

            if ((transform.position - target).sqrMagnitude <= 0.0025f)
            {
                _pathIndex++;
                if (_pathIndex >= _path.Length)
                {
                    FinishWalk();
                }
            }
        }

        private void FinishWalk()
        {
            if (_mode == Mode.Entering)
            {
                _mode = _faceTarget != null ? Mode.Facing : Mode.Idle;
                if (_mode == Mode.Idle)
                {
                    CompleteArrival();
                }
            }
            else if (_mode == Mode.Leaving)
            {
                _mode = Mode.Idle;
                Departed?.Invoke();
                Destroy(gameObject);
            }
        }

        private void FaceStep()
        {
            Vector3 toTarget = _faceTarget.position - transform.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude < 0.0001f)
            {
                CompleteArrival();
                return;
            }

            Quaternion lookRotation = Quaternion.LookRotation(toTarget.normalized);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, turnSpeed * Time.deltaTime);

            if (Quaternion.Angle(transform.rotation, lookRotation) < 1f)
            {
                _mode = Mode.Idle;
                CompleteArrival();
            }
        }

        private void CompleteArrival()
        {
            if (HasArrived)
            {
                return;
            }

            HasArrived = true;
            Arrived?.Invoke();
        }
    }
}
