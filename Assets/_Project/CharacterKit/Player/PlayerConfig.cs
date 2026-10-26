using UnityEngine;

namespace CharacterKit.Player
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "CharacterKit/Player Config")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 6f;
        [SerializeField] private float _rotationSpeed = 720f;
        [SerializeField] private float _gravity = -25f;

        public float MoveSpeed => _moveSpeed;
        public float RotationSpeed => _rotationSpeed;
        public float Gravity => _gravity;
    }
}
