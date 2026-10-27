using UnityEngine;

namespace CharacterKit.Player
{
    public class DeadState : PlayerState
    {
        public DeadState(PlayerBase owner) : base(owner) { }

        public override void Enter()
        {
            // OnDisable çalışır, tüm aksiyonlar kapanır ve event'lerden çıkılır.
            Owner.InputReader.enabled = false;
        }

        public override void Tick(float deltaTime)
        {
            // Yatay hız sıfır, yerçekimi çalışmaya devam eder (havadayken ölürse düşer).
            Owner.Motor.Move(Vector3.zero, deltaTime);
        }

        public override void Exit()
        {
            // Şimdilik kullanılmıyor, ileride yeniden doğma eklenirse girdi geri açılır.
            Owner.InputReader.enabled = true;
        }

    }
}
