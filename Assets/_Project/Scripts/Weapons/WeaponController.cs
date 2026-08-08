using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NeonBreach
{
    public enum WeaponKind { Pistol, Rifle, Shotgun, GrenadeLauncher, Railgun, Melee }

    public sealed class WeaponController : MonoBehaviour
    {
        public event System.Action<WeaponKind, int, int> WeaponChanged;
        private WeaponKind _current = WeaponKind.Pistol;
        private int[] _magazines = { 12, 30, 6, 4, 100, 0 };
        private int[] _reserve = { 72, 120, 30, 12, 100, 0 };
        private bool _reloading;
        private float _nextShot;
        private Camera _camera;
        private Health _health;
        private PlayerController _player;

        private void Start()
        {
            _camera = Camera.main; _health = GetComponent<Health>(); _player = GetComponent<PlayerController>();
            Notify();
        }
        private void Update()
        {
            if (!_player.ControlsEnabled || _health.IsDead || Keyboard.current == null) return;
            for (int i = 0; i < 6; i++) if (Keyboard.current[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) Select((WeaponKind)i);
            if (Keyboard.current.rKey.wasPressedThisFrame) StartCoroutine(Reload());
            if (Mouse.current.leftButton.isPressed && Time.time >= _nextShot && !_reloading) Fire();
        }
        private void Select(WeaponKind kind) { _current = kind; _reloading = false; StopAllCoroutines(); Notify(); }
        private void Fire()
        {
            if (_current != WeaponKind.Melee && _magazines[(int)_current] <= 0) { StartCoroutine(Reload()); return; }
            _nextShot = Time.time + FireInterval(_current);
            if (_current != WeaponKind.Melee) _magazines[(int)_current]--;
            switch (_current)
            {
                case WeaponKind.Pistol: Hitscan(24, 100f, 0f); break;
                case WeaponKind.Rifle: Hitscan(11, 85f, 0.035f); break;
                case WeaponKind.Shotgun: for (int i = 0; i < 10; i++) Hitscan(9, 24f, 0.16f); break;
                case WeaponKind.GrenadeLauncher: LaunchGrenade(); break;
                case WeaponKind.Railgun: RailShot(); break;
                case WeaponKind.Melee: Melee(); break;
            }
            Notify();
        }
        private float FireInterval(WeaponKind kind) => kind switch { WeaponKind.Pistol => .35f, WeaponKind.Rifle => .09f, WeaponKind.Shotgun => .8f, WeaponKind.GrenadeLauncher => 1.1f, WeaponKind.Railgun => .65f, _ => .7f };
        private IEnumerator Reload()
        {
            int index = (int)_current; if (_reloading || _current == WeaponKind.Melee || _magazines[index] >= MagazineSize(_current) || _reserve[index] == 0) yield break;
            _reloading = true; yield return new WaitForSeconds(_current == WeaponKind.Shotgun ? .6f : 1.15f);
            int need = MagazineSize(_current) - _magazines[index]; int load = Mathf.Min(need, _reserve[index]); _magazines[index] += load; _reserve[index] -= load; _reloading = false; Notify();
        }
        private int MagazineSize(WeaponKind kind) => kind switch { WeaponKind.Pistol => 12, WeaponKind.Rifle => 30, WeaponKind.Shotgun => 6, WeaponKind.GrenadeLauncher => 4, WeaponKind.Railgun => 100, _ => 0 };
        private void Hitscan(int damage, float range, float spread)
        {
            Vector3 direction = _camera.transform.forward;
            direction = Quaternion.Euler(Random.Range(-spread, spread) * 60f, Random.Range(-spread, spread) * 60f, 0f) * direction;
            if (Physics.Raycast(_camera.transform.position, direction, out RaycastHit hit, range))
            {
                Health target = hit.collider.GetComponent<Health>(); if (target != null) target.Damage(damage, Faction.Player);
                StartCoroutine(Tracer(_camera.transform.position, hit.point));
            }
            else StartCoroutine(Tracer(_camera.transform.position, _camera.transform.position + direction * range));
        }
        private void RailShot()
        {
            RaycastHit[] hits = Physics.RaycastAll(_camera.transform.position, _camera.transform.forward, 90f);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance)); int pierced = 0; Vector3 end = _camera.transform.position + _camera.transform.forward * 90f;
            foreach (RaycastHit hit in hits) { end = hit.point; Health target = hit.collider.GetComponent<Health>(); if (target != null && target.Faction == Faction.Enemy) { target.Damage(58, Faction.Player); if (++pierced >= 3) break; } }
            StartCoroutine(Tracer(_camera.transform.position, end, Color.cyan));
        }
        private void Melee()
        {
            Collider[] targets = Physics.OverlapSphere(transform.position + transform.forward * 1.2f, 1.5f);
            foreach (Collider item in targets) { Health target = item.GetComponent<Health>(); if (target != null && target.Faction == Faction.Enemy && Vector3.Dot(transform.forward, (target.transform.position - transform.position).normalized) > .4f) target.Damage(35, Faction.Player); }
        }
        private void LaunchGrenade()
        {
            GameObject grenade = GameObject.CreatePrimitive(PrimitiveType.Sphere); grenade.name = "Grenade"; grenade.transform.position = _camera.transform.position + _camera.transform.forward;
            grenade.transform.localScale = Vector3.one * .35f; Rigidbody body = grenade.AddComponent<Rigidbody>(); body.AddForce((_camera.transform.forward * 17f + Vector3.up * 4f), ForceMode.VelocityChange); grenade.AddComponent<GrenadeProjectile>();
        }
        private IEnumerator Tracer(Vector3 start, Vector3 end, Color? color = null)
        {
            GameObject lineObject = new GameObject("Tracer"); LineRenderer line = lineObject.AddComponent<LineRenderer>(); line.material = new Material(Shader.Find("Sprites/Default")); line.positionCount = 2; line.startWidth = .025f; line.endWidth = .01f; line.startColor = line.endColor = color ?? new Color(1f, .75f, .15f); line.SetPositions(new[] { start, end }); yield return new WaitForSeconds(.06f); Destroy(lineObject);
        }
        private void Notify() => WeaponChanged?.Invoke(_current, _magazines[(int)_current], _reserve[(int)_current]);
    }
}
