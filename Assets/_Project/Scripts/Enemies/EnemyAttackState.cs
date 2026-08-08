namespace NeonBreach
{
    public sealed class EnemyAttackState : IEnemyState
    {
        private readonly EnemyBrain _brain;
        public EnemyAttackState(EnemyBrain brain) => _brain = brain;
        public void Enter() { }
        public void Tick() { if (_brain.DistanceToPlayer > 2.2f) { _brain.SetState(new EnemyChaseState(_brain)); return; } _brain.transform.LookAt(new UnityEngine.Vector3(_brain.Player.position.x, _brain.transform.position.y, _brain.Player.position.z)); _brain.Shoot(); }
        public void Exit() { }
    }
}
