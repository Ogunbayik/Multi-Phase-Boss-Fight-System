using UnityEngine;

namespace CharacterKit.Boss
{
    [CreateAssetMenu(fileName = "BossConfig", menuName = "CharacterKit/Boss Config")]
    public class BossConfig : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 3.5f;
        [SerializeField] private float _rotationSpeed = 360f;
        [SerializeField] private float _gravity = -25f;

        [Header("Awareness")]
        [SerializeField] private float _detectionRange = 15f;
        [SerializeField] private float _stoppingDistance = 2.5f;

        public float MoveSpeed => _moveSpeed;
        public float RotationSpeed => _rotationSpeed;
        public float Gravity => _gravity;
        public float DetectionRange => _detectionRange;
        public float StoppingDistance => _stoppingDistance;
    }
}
