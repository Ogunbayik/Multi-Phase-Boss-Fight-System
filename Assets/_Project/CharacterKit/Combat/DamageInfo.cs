using UnityEngine;

namespace CharacterKit.Combat
{
    public class DamageInfo : MonoBehaviour
    {
        public readonly float Amount;
        public readonly GameObject Source;
        public readonly Vector3 HitPoint;
        public readonly Vector3 Direction;

        public DamageInfo(float amount, GameObject source, Vector3 hitPoint, Vector3 direction)
        {
            Amount = amount;
            Source = source;
            HitPoint = hitPoint;
            Direction = direction;
        }
    }
}
