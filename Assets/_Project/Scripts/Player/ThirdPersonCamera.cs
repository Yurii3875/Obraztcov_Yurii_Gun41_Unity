using UnityEngine;
using UnityEngine.InputSystem;

namespace NeonBreach
{
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        private Transform _target;
        private float _yaw = 28f;
        private float _pitch = 18f;
        public void Initialize(Transform target) => _target = target;
        private void LateUpdate()
        {
            if (_target == null) return;
            Vector2 look = Mouse.current == null ? Vector2.zero : Mouse.current.delta.ReadValue();
            _yaw += look.x * 0.12f; _pitch = Mathf.Clamp(_pitch - look.y * 0.12f, -15f, 55f);
            bool ads = Mouse.current != null && Mouse.current.rightButton.isPressed;
            float distance = ads ? 2.4f : 5f;
            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 focus = _target.position + Vector3.up * 1.35f;
            transform.position = focus - rotation * Vector3.forward * distance;
            transform.rotation = rotation;
            GetComponent<Camera>().fieldOfView = Mathf.Lerp(GetComponent<Camera>().fieldOfView, ads ? 52f : 70f, 10f * Time.deltaTime);
        }
    }
}
