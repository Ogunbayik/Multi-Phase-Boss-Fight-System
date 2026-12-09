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
        [SerializeField] private FieldAttackData _fieldAttack;
        [SerializeField] private LayerMask _hitLayers;
        [SerializeField] private float _attackCooldown = 1.5f;


        [Header("Field")]
        [SerializeField] private float _fieldRadius = 10f;
        [SerializeField] private float _fieldDamagePerTick = 10f;
        [SerializeField] private float _fieldDamagePerInterval = 0.5f;


        [Header("Decision")]
        [SerializeField] private float _minAttackScore = 0.15f;
        [SerializeField] private float _repeatPenalty = 0.6f;


        [Header("Phases")]
        [SerializeField] private BossPhaseData[] _phases;


        [Header("Pacing")]
        [Tooltip("Her saldırıdan sonra bir sonraki saldırıya kadar beklenen süre (rastgele).")]
        [SerializeField] private float _attackGapMin = 1.2f;
        [SerializeField] private float _attackGapMax = 2.5f;
        [Tooltip("Boss bu mesafeye girince kovalamayı bırakıp oyuncunun etrafında dolaşmaya başlar.")]
        [SerializeField] private float _strafeEnterDistance = 7f;
        [SerializeField] private float _strafeSpeedMultiplier = 0.6f;
        [Tooltip("Saldırı zamanı geldi ama kullanılabilir saldırı yokken yaklaşma hızı (m/sn).")]
        [SerializeField] private float _closeInSpeed = 0.8f;
        [SerializeField] private float _strafeSwitchMin = 1.5f;
        [SerializeField] private float _strafeSwitchMax = 3f;


        public float MoveSpeed => _moveSpeed;
        public float RotationSpeed => _rotationSpeed;
        public float Gravity => _gravity;
        public float DetectionRange => _detectionRange;
        public float StoppingDistance => _stoppingDistance;
        public MeleeAttackData SwingAttack => _swingAttack;
        public ChargeAttackData ChargeAttack => _chargeAttack;
        public RangedAttackData RangedAttack => _rangedAttack;
        public MeteorRainData MeteorRain => _meteorRain;
        public FieldAttackData FieldAttack => _fieldAttack;
        public LayerMask HitLayers => _hitLayers;
        public float AttackCooldown => _attackCooldown;
        public float FieldRadius => _fieldRadius;
        public float FieldDamagePerTick => _fieldDamagePerTick;
        public float FieldDamagePerInterval => _fieldDamagePerInterval;
        public float MinAttackScore => _minAttackScore;
        public float RepeatPenalty => _repeatPenalty;
        public BossPhaseData[] Phases => _phases;
        public float AttackGapMin => _attackGapMin;
        public float AttackGapMax => _attackGapMax;
        public float StrafeEnterDistance => _strafeEnterDistance;
        public float StrafeSpeedMultiplier => _strafeSpeedMultiplier;
        public float CloseInSpeed => _closeInSpeed;
        public float StrafeSwitchMin => _strafeSwitchMin;
        public float StrafeSwitchMax => _strafeSwitchMax;
    }
}
