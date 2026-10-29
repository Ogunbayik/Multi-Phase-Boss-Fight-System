using UnityEngine;

namespace CharacterKit.Boss
{
    public static class UtilityCurves
    {
        public static float Trapezoid(float value, float min, float idealMin, float idealMax, float max)
        {
            if (value < min || value > max) 
                return 0f;

            if (value < idealMin) 
                return Mathf.InverseLerp(min, idealMin, value);

            if (value <= idealMax) 
                return 1f;

            return 1f - Mathf.InverseLerp(idealMax, max, value);
        }
    }
}