using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CharacterKit.Player
{
    public class PlayerInputReader : MonoBehaviour
    {
        [Header("Actions")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _dodgeAction;
        [SerializeField] private InputActionReference _attackAction;

        [Header("Settings")]
        [SerializeField] private float _dodgeBufferTime = 0.15f;
        [SerializeField] private float _attackBufferTime = 0.15f;

        private float _lastDodgePressTime = float.NegativeInfinity;
        private float _lastAttackPressTime = float.NegativeInfinity;

        public Vector2 Move => _moveAction != null ? _moveAction.action.ReadValue<Vector2>() : Vector2.zero;

        public event Action OnAttackPressed;

        private void OnEnable()
        {
            EnableAction(_moveAction);
            EnableAction(_dodgeAction);
            EnableAction(_attackAction);

            if (_dodgeAction != null) 
                _dodgeAction.action.performed += HandleDodgePerformed;

            if (_attackAction != null) 
                _attackAction.action.performed += HandleAttackPerformed;
        }

        private void OnDisable()
        {
            if (_dodgeAction != null) 
                _dodgeAction.action.performed -= HandleDodgePerformed;

            if (_attackAction != null) 
                _attackAction.action.performed -= HandleAttackPerformed;

            DisableAction(_moveAction);
            DisableAction(_dodgeAction);
            DisableAction(_attackAction);
        }
        public bool ConsumeDodge()
        {
            if (Time.time - _lastDodgePressTime > _dodgeBufferTime) 
                return false;

            _lastDodgePressTime = float.NegativeInfinity;
            return true;
        }
        public bool ConsumeAttack()
        {
            if (Time.time - _lastAttackPressTime > _attackBufferTime) 
                return false;

            _lastAttackPressTime = float.NegativeInfinity;
            return true;
        }
        private void HandleDodgePerformed(InputAction.CallbackContext context) => _lastDodgePressTime = Time.time;
        private void HandleAttackPerformed(InputAction.CallbackContext context)
        {
            _lastAttackPressTime = Time.time;
            OnAttackPressed?.Invoke();
        }

        private static void EnableAction(InputActionReference reference)
        {
            if (reference != null) 
                reference.action.Enable();
        }
        private static void DisableAction(InputActionReference reference)
        {
            if (reference != null) 
                reference.action.Disable();
        }
    }
}
