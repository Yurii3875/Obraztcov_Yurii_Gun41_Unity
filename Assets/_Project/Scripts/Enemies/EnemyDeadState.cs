namespace NeonBreach
{
    public sealed class EnemyDeadState : IEnemyState
    {
        private readonly EnemyBrain _brain;
        public EnemyDeadState(EnemyBrain brain) => _brain = brain;
        public void Enter() { _brain.transform.localScale = new UnityEngine.Vector3(1f, .2f, 1f); }
        public void Tick() { }
        public void Exit() { }
    }
}
