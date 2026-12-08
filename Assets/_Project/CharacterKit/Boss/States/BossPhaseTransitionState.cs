using UnityEngine;

namespace CharacterKit.Boss
{
    // Faz geçişi: boss kısa süre dokunulmaz olur, uyarı verir, oyuncuya döner.
    public class BossPhaseTransitionState : BossState
    {
        private float _elapsed;

        public BossPhaseTransitionState(BossBase owner) : base(owner) { }

        public override void Enter()
        {
            _elapsed = 0f;
            Owner.Health.IsInvulnerable = true;
            Owner.RaiseTelegraph(Owner.CurrentPhase.TransitionDuration);
            Owner.RaisePhaseTransitionStarted(Owner.CurrentPhase);

            Owner.Field.Begin(
                center: Owner.transform.position,
                source: Owner.gameObject,
                hitLayers: Owner.Config.HitLayers,
                maxRadius: Owner.Config.FieldRadius,
                duration: Owner.CurrentPhase.TransitionDuration,
                damagePerTick: Owner.Config.FieldDamagePerTick,
                tickInterval: Owner.Config.FieldDamagePerInterval);
        }

        public override void Tick(float deltaTime)
        {
            _elapsed += deltaTime;

            Owner.Motor.Move(Vector3.zero, deltaTime);
            Owner.Motor.RotateTowards(Owner.DirectionToTarget, deltaTime);

            if (_elapsed >= Owner.CurrentPhase.TransitionDuration)
                Owner.StateMachine.ChangeState(Owner.Chase);
        }

        public override void Exit()
        {
            Owner.Health.IsInvulnerable = false;
            Owner.RaisePhaseTransitionFinished(Owner.PhaseIndex);
        }
    }
}