using UnityEngine;

namespace CharacterKit.Core
{
    public static class VectorExtensions
    {
        public static Vector3 Flat(this Vector3 vector)
        {
            return new Vector3(vector.x, 0f, vector.z);
        }
    }
}
