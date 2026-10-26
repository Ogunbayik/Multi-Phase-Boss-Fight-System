using UnityEngine;

namespace CharacterKit.Combat
{
    public interface IDamageable
    {
        bool IsDead { get; }
        void TakeDamage(DamageInfo info);
    }
}
