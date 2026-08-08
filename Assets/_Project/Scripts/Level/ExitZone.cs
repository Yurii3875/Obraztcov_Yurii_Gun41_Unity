using UnityEngine;

namespace NeonBreach
{
    public sealed class ExitZone : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerController>() != null) FindFirstObjectByType<GameFlow>()?.TryWin();
        }
    }
}
