using CharacterKit.Combat;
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

        [Header("Dodge")]
        [SerializeField] private float _dodgeSpeed = 12f;
        [SerializeField] private float _dodgeDuration = 0.35f;
        [SerializeField] private float _dodgeCooldown = 0.4f;
        [SerializeField] private float _dodgeInvulnerableTime = 0.25f;

        [Header("Combat")]
        [SerializeField] private MeleeAttackData _lightAttack;
        [SerializeField] private LayerMask _hitLayers;

        public float MoveSpeed => _moveSpeed;
        public float RotationSpeed => _rotationSpeed;
        public float Gravity => _gravity;
        public float DodgeSpeed => _dodgeSpeed;
        public float DodgeDuration => _dodgeDuration;
        public float DodgeCooldown => _dodgeCooldown;
        public float DodgeInvulnerableTime => _dodgeInvulnerableTime;
        public MeleeAttackData LightAttack => _lightAttack;
        public LayerMask HitLayers => _hitLayers;
    }
}
