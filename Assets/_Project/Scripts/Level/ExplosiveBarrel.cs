using UnityEngine;

namespace NeonBreach
{
    [RequireComponent(typeof(Health))]
    public sealed class ExplosiveBarrel : MonoBehaviour
    {
        private void Awake() => GetComponent<Health>().Died += Explode;
        private void Explode(Health _)
        {
            Collider[] targets = Physics.OverlapSphere(transform.position, 5f);
            foreach (Collider item in targets)
            {
                Health health = item.GetComponent<Health>(); if (health != null) health.Damage(50, Faction.Neutral);
                if (item.attachedRigidbody != null) item.attachedRigidbody.AddExplosionForce(550f, transform.position, 5f);
            }
            Destroy(gameObject);
        }
    }

    public sealed class GrenadeProjectile : MonoBehaviour
    {
        private float _life = 2.2f;
        private void Update() { _life -= Time.deltaTime; if (_life <= 0f) Explode(); }
        private void OnCollisionEnter(Collision _) => Invoke(nameof(Explode), .15f);
        private void Explode()
        {
            Collider[] targets = Physics.OverlapSphere(transform.position, 5f);
            foreach (Collider item in targets) { Health health = item.GetComponent<Health>(); if (health != null) health.Damage(70, Faction.Player); if (item.attachedRigidbody != null) item.attachedRigidbody.AddExplosionForce(700f, transform.position, 5f); }
            Destroy(gameObject);
        }
    }
}
