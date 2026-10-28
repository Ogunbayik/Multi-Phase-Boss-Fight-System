using UnityEngine;

namespace CharacterKit.Boss
{
    public class BossDeadState : BossState
    {
        public BossDeadState(BossBase owner) : base(owner) { }

        public override void Tick(float deltaTime)
        {
            // Yatay hız sıfır, yerçekimi çalışmaya devam eder.
            Owner.Motor.Move(Vector3.zero, deltaTime);
        }
    }
}