using CharacterKit.Core;
using UnityEngine;

namespace CharacterKit.Boss
{
    [RequireComponent(typeof(CharacterController))]
    public class BossMotor : MonoBehaviour
    {
        private CharacterController _controller;
        private BossConfig _config;
        private float _verticalVelocity;

        public float FootY => _controller.bounds.min.y;
        public void Initialize(BossConfig config)
        {
            _config = config;
            _controller = GetComponent<CharacterController>();
        }

        public void Move(Vector3 horizontalVelocity, float deltaTime)
        {
            if (_controller.isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = -2f;

            _verticalVelocity += _config.Gravity * deltaTime;

            Vector3 velocity = horizontalVelocity;
            velocity.y = _verticalVelocity;

            _controller.Move(velocity * deltaTime);
        }

        public void RotateTowards(Vector3 direction, float deltaTime)
        {
            direction = direction.Flat();
            if (direction.sqrMagnitude < 0.001f) 
                return;

            Quaternion target = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, target, _config.RotationSpeed * deltaTime);
        }
        public void SnapRotation(Vector3 direction)
        {
            direction = direction.Flat();
            if (direction.sqrMagnitude < 0.001f)
                return;

            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}
