using UnityEngine;

namespace NeonBreach
{
    public sealed class MinimapCamera : MonoBehaviour
    {
        private Transform _target;
        public void Initialize(Transform target) => _target = target;
        private void LateUpdate() { if (_target == null) return; transform.position = _target.position + Vector3.up * 42f; transform.rotation = Quaternion.Euler(90f, 0f, 0f); }
    }
}
