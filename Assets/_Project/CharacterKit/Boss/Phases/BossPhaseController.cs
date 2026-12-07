using System;
using CharacterKit.Combat;
using UnityEngine;

namespace CharacterKit.Boss
{
    // Can oranına göre faz değiştirir. Fazlar sadece ileri gider.
    [RequireComponent(typeof(BossBase))]
    [RequireComponent(typeof(Health))]
    public class BossPhaseController : MonoBehaviour
    {
        private BossBase _boss;
        private Health _health;
        private int _phaseIndex = -1;

        public event Action<int> OnPhaseChanged;

        private void Awake()
        {
            _boss = GetComponent<BossBase>();
            _health = GetComponent<Health>();
        }
        private void OnEnable() => _health.OnHealthChanged += HandleHealthChanged;
        private void OnDisable() => _health.OnHealthChanged -= HandleHealthChanged;

        private void Start() => Evaluate(_health.CurrentHealth, _health.Max);

        private void HandleHealthChanged(float current, float max) => Evaluate(current, max);

        private void Evaluate(float current, float max)
        {
            BossPhaseData[] phases = _boss.Config.Phases;
            if (phases == null || phases.Length == 0 || _health.IsDead) 
                return;

            float fraction = current / max;
            int target = -1;

            // Fazlar eşiği büyükten küçüğe sıralı olmalı.
            for (int i = 0; i < phases.Length; i++)
            {
                if (fraction <= phases[i].HealthThreshold) 
                    target = i;
            }

            if (target > _phaseIndex) 
                EnterPhase(target);
        }

        private void EnterPhase(int index)
        {
            bool isFirstPhase = _phaseIndex < 0;
            _phaseIndex = index;

            BossPhaseData phase = _boss.Config.Phases[index];
            _boss.CurrentPhase = phase;
            _boss.Brain.SetWeights(phase);
            OnPhaseChanged?.Invoke(index);

            // Dövüşün başlangıç fazında geçiş animasyonu yok.
            if (!isFirstPhase)
                _boss.StateMachine.ChangeState(_boss.PhaseTransition);
        }
    }
}