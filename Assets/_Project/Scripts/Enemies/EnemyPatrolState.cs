namespace NeonBreach
{
    public sealed class EnemyPatrolState : IEnemyState
    {
        private readonly EnemyBrain _brain;
        public EnemyPatrolState(EnemyBrain brain) => _brain = brain;
        public void Enter() { }
        public void Tick()
        {
            if (_brain.CanSeePlayer) { _brain.SetState(_brain.Type == EnemyArchetype.Shooter ? new EnemyCombatState(_brain) : new EnemyChaseState(_brain)); return; }
            _brain.MoveTowards(_brain.PatrolPoint, 1.4f);
        }
        public void Exit() { }
    }
}
