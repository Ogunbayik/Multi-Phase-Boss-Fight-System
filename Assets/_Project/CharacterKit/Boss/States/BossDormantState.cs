using UnityEngine;

namespace CharacterKit.Boss
{
    public class BossDormantState : BossState
    {
        public BossDormantState(BossBase owner) : base(owner) { }

        public bool IsDormant { get; private set; }

        public override void Enter()
        {
            IsDormant = true;
            Owner.Health.IsInvulnerable = true;
        }

        // Yerinde durur, yerçekimi çalışmaya devam eder.
        public override void Tick(float deltaTime)
        {
            Owner.Motor.Move(Vector3.zero, deltaTime);
        }

        public override void Exit()
        {
            IsDormant = false;
            Owner.Health.IsInvulnerable = false;
        }
    }
}
