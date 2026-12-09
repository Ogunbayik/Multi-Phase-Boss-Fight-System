using UnityEngine;

namespace CharacterKit.Visuals
{
    public static class BossAnimations
    {
        public static readonly int Idle = Animator.StringToHash("Idle");
        public static readonly int Locomotion = Animator.StringToHash("Locomotion");

        public static readonly int LieDown = Animator.StringToHash("LieDown");
        public static readonly int Death = Animator.StringToHash("Death");
        public static readonly int PowerUp = Animator.StringToHash("PowerUp");

        public static readonly int MoveX = Animator.StringToHash("MoveX");
        public static readonly int MoveZ = Animator.StringToHash("MoveZ");
    }
}
