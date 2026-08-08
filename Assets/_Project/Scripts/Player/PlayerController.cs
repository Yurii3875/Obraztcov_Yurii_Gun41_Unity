using UnityEngine;
using UnityEngine.InputSystem;

namespace NeonBreach
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private float _walkSpeed = 5.2f;
        [SerializeField] private float _runSpeed = 8.0f;
        [SerializeField] private float _jumpHeight = 1.4f;
        [SerializeField] private float _gravity = -22f;
        private CharacterController _character;
        private Transform _cameraTransform;
        private Health _health;
        private float _verticalVelocity;
        private bool _controlsEnabled;
        public Health Health => _health;
        public bool ControlsEnabled => _controlsEnabled;

        private void Awake() => _character = GetComponent<CharacterController>();
        private void Start() => _cameraTransform = Camera.main.transform;
        public void SetHealth(Health health) { _health = health; _health.Died += OnDied; }
        public void SetControls(bool enabled) { _controlsEnabled = enabled; if (!enabled) _verticalVelocity = 0f; }

        private void Update()
        {
            if (!_controlsEnabled || _health.IsDead) return;
            Vector2 input = Keyboard.current == null ? Vector2.zero : new Vector2(
                (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0),
                (Keyboard.current.wKey.isPressed ? 1 : 0) - (Keyboard.current.sKey.isPressed ? 1 : 0));
            Vector3 forward = Vector3.ProjectOnPlane(_cameraTransform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(_cameraTransform.right, Vector3.up).normalized;
            Vector3 movement = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
            float speed = Keyboard.current.leftShiftKey.isPressed ? _runSpeed : _walkSpeed;
            if (movement.sqrMagnitude > 0.01f)
            {
                transform.forward = Vector3.Slerp(transform.forward, movement, 14f * Time.deltaTime);
            }
            if (_character.isGrounded)
            {
                _verticalVelocity = -1.5f;
                if (Keyboard.current.spaceKey.wasPressedThisFrame) _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
            }
            _verticalVelocity += _gravity * Time.deltaTime;
            _character.Move((movement * speed + Vector3.up * _verticalVelocity) * Time.deltaTime);
        }
        private void OnDied(Health _) => SetControls(false);
    }
}
