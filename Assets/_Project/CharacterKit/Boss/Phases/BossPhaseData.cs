using UnityEngine;

namespace CharacterKit.Boss
{
    [CreateAssetMenu(fileName = "BossPhaseData", menuName = "CharacterKit/Boss Phase Data")]
    public class BossPhaseData : ScriptableObject
    {
        [Header("Indentity")]
        [SerializeField] private int _phaseIndex;

        [Header("Entry")]
        [Tooltip("Can oranı bu değerin altına inince faz başlar. 1 = dövüşün başı.")]
        [SerializeField, Range(0f, 1f)] private float _healthThreshold = 1f;
        [SerializeField] private float _transitionDuration = 1.5f;

        [Header("Behavior")]
        [SerializeField] private float _moveSpeedMultiplier = 1f;
        [Tooltip("Listede olmayan saldırıların ağırlığı 1, 0 yazılırsa o fazda kullanılmaz.")]
        [SerializeField] private AttackWeight[] _attackWeights;

        [Header("Environment")]
        [SerializeField] private Color _sunLightColor;



        public int PhaseIndex => _phaseIndex;
        public float HealthThreshold => _healthThreshold;
        public float TransitionDuration => _transitionDuration;
        public float MoveSpeedMultiplier => _moveSpeedMultiplier;
        public AttackWeight[] AttackWeights => _attackWeights;
        public Color SunLightColor => _sunLightColor;
    }
}