using System.Collections;
using UnityEngine;

namespace NeonBreach
{
    public enum EnemyArchetype { Shooter, Charger }

    public sealed class EnemyBrain : MonoBehaviour
    {
        [SerializeField] private float _viewRadius = 18f;
        [SerializeField] private float _viewAngle = 110f;
        private EnemyArchetype _type;
        private Transform _player;
        private Health _health;
        private GameFlow _flow;
        private IEnemyState _state;
        private Vector3 _spawn;
        private float _nextAttack;
        public Transform Player => _player;
        public EnemyArchetype Type => _type;
        public bool CanSeePlayer
        {
            get
            {
                if (_player == null || Vector3.Distance(transform.position, _player.position) >= _viewRadius) return false;
                Vector3 origin = transform.position + Vector3.up;
                Vector3 direction = (_player.position + Vector3.up - origin).normalized;
                if (Vector3.Angle(transform.forward, direction) >= _viewAngle * .5f) return false;
                return Physics.Raycast(origin, direction, out RaycastHit hit, _viewRadius) && hit.collider.GetComponent<PlayerController>() != null;
            }
        }
        public float DistanceToPlayer => _player == null ? 999f : Vector3.Distance(transform.position, _player.position);
        public bool AttackReady => Time.time >= _nextAttack;
        public void Initialize(EnemyArchetype type, Transform player, Health health, GameFlow flow)
        {
            _type = type; _player = player; _health = health; _flow = flow; _spawn = transform.position;
            _health.Died += OnDied; SetState(new EnemyPatrolState(this));
        }
        private void Update() => _state?.Tick();
        public void SetState(IEnemyState next) { _state?.Exit(); _state = next; _state.Enter(); }
        public void MoveTowards(Vector3 destination, float speed)
        {
            Vector3 delta = destination - transform.position; delta.y = 0f; if (delta.sqrMagnitude < .05f) return;
            transform.forward = Vector3.Slerp(transform.forward, delta.normalized, 7f * Time.deltaTime);
            transform.position += transform.forward * speed * Time.deltaTime;
        }
        public void Shoot()
        {
            if (!AttackReady) return; _nextAttack = Time.time + (_type == EnemyArchetype.Shooter ? 1.1f : .85f);
            StartCoroutine(AttackRoutine());
        }
        private IEnumerator AttackRoutine()
        {
            yield return new WaitForSeconds(.22f);
            if (_player == null) yield break;
            if (_type == EnemyArchetype.Shooter)
            {
                Vector3 direction = ((_player.position + Vector3.up) - (transform.position + Vector3.up)).normalized;
                if (Physics.Raycast(transform.position + Vector3.up, direction, out RaycastHit hit, 18f)) hit.collider.GetComponent<Health>()?.Damage(8, Faction.Enemy);
            }
            else if (DistanceToPlayer < 2.1f) _player.GetComponent<Health>()?.Damage(15, Faction.Enemy);
        }
        public Vector3 PatrolPoint => _spawn + new Vector3(Mathf.Sin(Time.time * .35f) * 2.5f, 0f, Mathf.Cos(Time.time * .35f) * 2.5f);
        private void OnDied(Health _)
        {
            StopAllCoroutines(); _flow.EnemyDefeated(); SetState(new EnemyDeadState(this)); Destroy(gameObject, 2f);
        }
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = CanSeePlayer ? Color.red : Color.yellow; Gizmos.DrawWireSphere(transform.position, _viewRadius);
            Vector3 left = Quaternion.Euler(0f, -_viewAngle / 2f, 0f) * transform.forward; Vector3 right = Quaternion.Euler(0f, _viewAngle / 2f, 0f) * transform.forward;
            Gizmos.DrawLine(transform.position, transform.position + left * _viewRadius); Gizmos.DrawLine(transform.position, transform.position + right * _viewRadius);
        }
    }
}
