using UnityEngine;

namespace Altr.ItemsSystem.Demo
{
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        [Header("Links")]
        [Tooltip("Объект камеры (дочерний), который наклоняется по вертикали. Поворот по горизонтали крутит весь игрок")]
        [SerializeField] private Transform _cameraRoot;

        [Header("Movement")]
        [Tooltip("Скорость ходьбы, м/с")]
        [SerializeField, Min(0f)] private float _moveSpeed = 5f;
        [Tooltip("Ускорение свободного падения (отрицательное значение)")]
        [SerializeField] private float _gravity = -20f;
        [Tooltip("Небольшая прижимающая скорость на земле, чтобы isGrounded не мигал на неровностях")]
        [SerializeField] private float _groundedVelocity = -2f;

        [Header("Look")]
        [Tooltip("Чувствительность мыши: градусов поворота на пиксель смещения")]
        [SerializeField, Min(0f)] private float _lookSensitivity = 0.1f;
        [Tooltip("Минимальный угол наклона камеры (взгляд вверх), градусы")]
        [SerializeField] private float _minPitch = -85f;
        [Tooltip("Максимальный угол наклона камеры (взгляд вниз), градусы")]
        [SerializeField] private float _maxPitch = 85f;

        private CharacterController _characterController;
        private PlayerInputReader _input;
        private float _pitch;
        private float _verticalVelocity;
        private float _speedMultiplier = 1f;
        private bool _isLookEnabled = true;

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
        }

        public void Init(PlayerInputReader input)
        {
            _input = input;
        }

        public void SetSpeedMultiplier(float multiplier) => _speedMultiplier = Mathf.Max(0f, multiplier);

        public void SetLookEnabled(bool enabled) => _isLookEnabled = enabled;

        private void Update()
        {
            if (_input == null)
                return;

            if (_isLookEnabled)
                UpdateLook();

            UpdateMovement();
        }

        private void UpdateLook()
        {
            Vector2 look = _input.Look * _lookSensitivity;

            transform.Rotate(Vector3.up, look.x, Space.Self);

            _pitch = Mathf.Clamp(_pitch - look.y, _minPitch, _maxPitch);
            _cameraRoot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void UpdateMovement()
        {
            Vector2 move = Vector2.ClampMagnitude(_input.Move, 1f);
            Vector3 horizontal = (transform.right * move.x + transform.forward * move.y) * (_moveSpeed * _speedMultiplier);

            if (_characterController.isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = _groundedVelocity;
            else
                _verticalVelocity += _gravity * Time.deltaTime;

            Vector3 velocity = horizontal + Vector3.up * _verticalVelocity;
            _characterController.Move(velocity * Time.deltaTime);
        }
    }
}
