using CharacterKit.Combat;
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

        [Header("Combat")]
        [SerializeField] private MeleeAttackData _swingAttack;
        [SerializeField] private ChargeAttackData _chargeAttack;
        [SerializeField] private RangedAttackData _rangedAttack;
        [SerializeField] private MeteorRainData _meteorRain;
        [SerializeField] private LayerMask _hitLayers;
        [SerializeField] private float _attackCooldown = 1.5f;


        [Header("Decision")]
        [SerializeField] private float _minAttackScore = 0.15f;
        [SerializeField] private float _repeatPenalty = 0.6f;


        [Header("Phases")]
        [SerializeField] private BossPhaseData[] _phases;


        public float MoveSpeed => _moveSpeed;
        public float RotationSpeed => _rotationSpeed;
        public float Gravity => _gravity;
        public float DetectionRange => _detectionRange;
        public float StoppingDistance => _stoppingDistance;
        public MeleeAttackData SwingAttack => _swingAttack;
        public ChargeAttackData ChargeAttack => _chargeAttack;
        public RangedAttackData RangedAttack => _rangedAttack;
        public MeteorRainData MeteorRain => _meteorRain;
        public LayerMask HitLayers => _hitLayers;
        public float AttackCooldown => _attackCooldown;
        public float MinAttackScore => _minAttackScore;
        public float RepeatPenalty => _repeatPenalty;
        public BossPhaseData[] Phases => _phases;
    }
}
