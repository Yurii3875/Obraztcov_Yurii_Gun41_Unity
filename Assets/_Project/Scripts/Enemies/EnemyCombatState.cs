namespace NeonBreach
{
    public sealed class EnemyCombatState : IEnemyState
    {
        private readonly EnemyBrain _brain;
        public EnemyCombatState(EnemyBrain brain) => _brain = brain;
        public void Enter() { }
        public void Tick()
        {
            if (!_brain.CanSeePlayer) { _brain.SetState(new EnemyPatrolState(_brain)); return; }
            if (_brain.DistanceToPlayer < 7f) _brain.MoveTowards(_brain.transform.position - (_brain.Player.position - _brain.transform.position).normalized * 3f, 3f);
            _brain.transform.LookAt(new UnityEngine.Vector3(_brain.Player.position.x, _brain.transform.position.y, _brain.Player.position.z)); _brain.Shoot();
        }
        public void Exit() { }
    }
}
