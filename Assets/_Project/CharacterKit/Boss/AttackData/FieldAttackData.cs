using UnityEngine;
using UnityEngine.Serialization;

namespace CharacterKit.Boss
{
    [CreateAssetMenu(fileName = "FieldAttackData", menuName = "CharacterKit/Field Attack Data")]
    public class FieldAttackData : ScriptableObject
    {
        [Header("Timing")]
        [Tooltip("Saldırının toplam süresi. Bitince boss Strafe'e döner. Klip uzunluğuna eşitse animasyon hızı 1 olur.")]
        [SerializeField] private float _totalTime = 1f;
        [Tooltip("Alanın başladığı an. Elin bıraktığı kareye denk gelmeli.")]
        [SerializeField] private float _fieldStartTime = 0.75f;


        [Header("Field")]
        [SerializeField] private float _fieldRadius = 10f;
        [Tooltip("Alanın tam boyuta büyüme süresi. Saldırı bittikten sonra da sürer.")]
        [SerializeField] private float _fieldDuration = 4f;
        [SerializeField] private float _fieldDamagePerTick = 10f;
        [FormerlySerializedAs("_fieldDamagePerInterval")]
        [SerializeField] private float _fieldTickInterval = 0.5f;


        [Header("Usage")]
        [SerializeField] private float _maxDistance = 4f;
        [SerializeField] private float _cooldown = 5f;


        [Header("Animation")]
        [SerializeField] private AnimationClip _animationClip;

        public float TotalTime => _totalTime;
        public float FieldStartTime => _fieldStartTime;
        public float FieldRadius => _fieldRadius;
        public float FieldDuration => _fieldDuration;
        public float FieldDamagePerTick => _fieldDamagePerTick;
        public float FieldTickInterval => _fieldTickInterval;
        public float MaxDistance => _maxDistance;
        public float Cooldown => _cooldown;
        public AnimationClip AnimationClip => _animationClip;
    }
}
