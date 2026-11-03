using UnityEngine;

namespace CharacterKit.Visuals
{
    public static class PlayerAnimations
    {
        private const string Speed = "Speed";
        private const string Locomotion = "Locomotion";
        private const string Dodge = "Dodge";
        private const string Death = "Death";
        private const string AttackSpeed = "AttackSpeed";


        public static readonly int SPEED_HASH = Animator.StringToHash(Speed);
        public static readonly int LOCOMOTION_HASH = Animator.StringToHash(Locomotion);
        public static readonly int DODGE_HASH = Animator.StringToHash(Dodge);
        public static readonly int DEATH_HASH = Animator.StringToHash(Death);
        public static readonly int ATTACK_SPEED_HASH = Animator.StringToHash(AttackSpeed);
    }
}