namespace NeonBreach
{
    public sealed class EnemyChaseState : IEnemyState
    {
        private readonly EnemyBrain _brain;
        public EnemyChaseState(EnemyBrain brain) => _brain = brain;
        public void Enter() { }
        public void Tick()
        {
            if (!_brain.CanSeePlayer && _brain.DistanceToPlayer > 20f) { _brain.SetState(new EnemyPatrolState(_brain)); return; }
            if (_brain.DistanceToPlayer > 1.8f) _brain.MoveTowards(_brain.Player.position, 4.3f); else { _brain.SetState(new EnemyAttackState(_brain)); }
        }
        public void Exit() { }
    }
}
