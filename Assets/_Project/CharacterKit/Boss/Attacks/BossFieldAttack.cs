using UnityEngine;

namespace CharacterKit.Boss
{
    public class BossFieldAttack : IAttackStrategy
    {
        public string Name => "FieldAttack";

        public BossAttackType Type => BossAttackType.FieldAttack;

        public void Begin(BossBase boss)
        {

        }
        public bool CanUse(BossBase boss)
        {
            return true;
        }
        public void End(BossBase boss)
        {

        }
        public float Score(BossBase boss)
        {
            return 5f;
        }
        public bool Tick(BossBase boss, float deltaTime)
        {
            return true;
        }
    }
}
