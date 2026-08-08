using UnityEngine;

namespace NeonBreach
{
    public enum PickupType { Medkit, Ammo, Keycard }
    public sealed class Pickup : MonoBehaviour
    {
        private PickupType _type; private int _amount;
        public void Configure(PickupType type, int amount) { _type = type; _amount = amount; }
        private void Update() { transform.Rotate(Vector3.up, 90f * Time.deltaTime); transform.position += Vector3.up * Mathf.Sin(Time.time * 3f) * .002f; }
        private void OnTriggerEnter(Collider other)
        {
            PlayerController player = other.GetComponent<PlayerController>(); if (player == null) return;
            PlayerInventory inventory = player.GetComponent<PlayerInventory>();
            if (_type == PickupType.Medkit) player.Health.Heal(_amount);
            if (_type == PickupType.Ammo) inventory.AddAmmo(_amount);
            if (_type == PickupType.Keycard) inventory.AddKeycard();
            Destroy(gameObject);
        }
    }
}
