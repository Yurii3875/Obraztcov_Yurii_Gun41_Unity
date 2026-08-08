using System.Collections;
using UnityEngine;

namespace NeonBreach
{
    public sealed class SlidingDoor : MonoBehaviour
    {
        public int RequiredCards { get; set; }
        private bool _opened;
        private void OnTriggerEnter(Collider other)
        {
            if (_opened) return; PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if (inventory != null && inventory.HasCards(RequiredCards)) StartCoroutine(Open());
        }
        private IEnumerator Open()
        {
            _opened = true; Vector3 start = transform.position; Vector3 end = start + Vector3.up * 5f;
            for (float t = 0f; t < 1f; t += Time.deltaTime * 1.8f) { transform.position = Vector3.Lerp(start, end, t * t * (3f - 2f * t)); yield return null; }
            transform.position = end; GetComponent<Collider>().enabled = false;
        }
    }
}
