namespace CharacterKit.Boss
{
    // Hangi saldırının çalışacağını bilmez, sadece seçilen strateji yürütür.
    public class BossAttackState : BossState
    {
        private IAttackStrategy _current;

        public BossAttackState(BossBase owner) : base(owner) { }

        public void SetAttack(IAttackStrategy attack) => _current = attack;

        public override void Enter() => _current.Begin(Owner);

        public override void Tick(float deltaTime)
        {
            if (_current.Tick(Owner, deltaTime))
                Owner.StateMachine.ChangeState(Owner.Chase);
        }

        public override void Exit()
        {
            _current.End(Owner);
            Owner.StartAttackGap();
        }
    }
}