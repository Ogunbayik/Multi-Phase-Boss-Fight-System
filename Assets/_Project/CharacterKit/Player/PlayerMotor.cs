using CharacterKit.Core;
using UnityEngine;

namespace CharacterKit.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        private CharacterController _controller;
        private PlayerConfig _config;
        private Transform _cameraTransform;
        private float _verticalVelocity;

        public float PlanarSpeed => _controller.velocity.Flat().magnitude;

        public void Initialize(PlayerConfig config, Transform cameraTransform)
        {
            _config = config;
            _cameraTransform = cameraTransform;
            _controller = GetComponent<CharacterController>();
        }

        public Vector3 GetCameraRelativeDirection(Vector2 input)
        {
            if (_cameraTransform == null) 
                return new Vector3(input.x, 0f, input.y);

            Vector3 forward = _cameraTransform.forward.Flat().normalized;
            Vector3 right = _cameraTransform.right.Flat().normalized;

            return Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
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
