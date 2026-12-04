using System;
using UnityEngine;

namespace CharacterKit.Player
{
    public class CutsceneState : PlayerState
    {
        public CutsceneState(PlayerBase owner) : base(owner) { }
        public override void Enter()
        {
            base.Enter();
            Owner.InputReader.enabled = false;
            ClearBufferedInput();
        }
        public override void Tick(float deltaTime)
        {
            Owner.Motor.Move(Vector3.zero, deltaTime);
        }
        public override void Exit()
        {
            base.Exit();
            ClearBufferedInput();
            Owner.InputReader.enabled = true;
        }
        private void ClearBufferedInput()
        {
            Owner.InputReader.ConsumeAttack();
            Owner.InputReader.ConsumeDodge();
        }
    }
}
