using UnityEngine;

namespace ThePrince.Player
{
    /// <summary>
    /// Controle em primeira pessoa (Input Manager legado): WASD + mouse look.
    /// O corpo não tem renderer — a câmera é dirigida pelo CameraDirector,
    /// que segue o headAnchor durante a exploração.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public Transform headAnchor;
        public float moveSpeed = 4f;
        public float lookSensitivity = 2.2f;
        public float maxPitch = 85f;
        public float gravity = -18f;

        public bool ControlEnabled { get; private set; }

        private CharacterController _characterController;
        private float _pitch;
        private float _verticalVelocity;

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
        }

        public void SetControlEnabled(bool enabled)
        {
            ControlEnabled = enabled;
            Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !enabled;
        }

        public void TeleportTo(Vector3 position, float yRotation)
        {
            _characterController.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yRotation, 0f));
            _pitch = 0f;
            if (headAnchor != null)
            {
                headAnchor.localRotation = Quaternion.identity;
            }

            _verticalVelocity = 0f;
            _characterController.enabled = true;
        }

        private void Update()
        {
            if (!ControlEnabled)
            {
                return;
            }

            float mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;
            transform.Rotate(0f, mouseX, 0f);
            _pitch = Mathf.Clamp(_pitch - mouseY, -maxPitch, maxPitch);
            if (headAnchor != null)
            {
                headAnchor.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }

            Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            input = Vector3.ClampMagnitude(input, 1f);
            Vector3 motion = transform.TransformDirection(input) * moveSpeed;

            if (_characterController.isGrounded)
            {
                _verticalVelocity = -1f;
            }
            else
            {
                _verticalVelocity += gravity * Time.deltaTime;
            }

            motion.y = _verticalVelocity;
            _characterController.Move(motion * Time.deltaTime);
        }
    }
}
