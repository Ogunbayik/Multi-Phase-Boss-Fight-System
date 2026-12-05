using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using Unity.Cinemachine;
using UnityEngine;

namespace CharacterKit.Game
{
    public class CameraController : MonoBehaviour
    {
        private enum CameraType
        {
            Game,
            Cinematic
        }

        private const int ACTIVE_PRIORITY = 10;
        private const int INACTIVE_PRIORITY = 0;

        private const float DEFAULT_HORIZONTAL_AXIS = 0f;
        private const float DEFAULT_VERTICAL_AXIS = 17.5f;


        [Header("Cinematic Cameras")]
        [SerializeField] private List<CinemachineCamera> _cinemachineCameras;


        [Header("Game Camera")]
        [SerializeField] private CinemachineCamera _gameCamera;
        [SerializeField] private CinemachineBrain _brain;


        private CinemachineInputAxisController _axisController;
        private CinemachineOrbitalFollow _orbitalFollow;
        private void Awake()
        {
            _axisController = _gameCamera.GetComponent<CinemachineInputAxisController>();
            _orbitalFollow = _gameCamera.GetComponent<CinemachineOrbitalFollow>();
        }
        private void Start() => ActivateCamera(CameraType.Game);
        public void EnterCutscene()
        {
            ActivateCamera(CameraType.Cinematic);

            _axisController.enabled = false;
        }
        public void ExitCutscene()
        {
            ActivateCamera(CameraType.Game);

            ResetCameraAxes();
            _axisController.enabled = true;
        }
        public async UniTask ExitCutsceneAsync(CancellationToken token)
        {
            ExitCutscene();

            await UniTask.NextFrame(token);
            await UniTask.WaitUntil(() => !_brain.IsBlending, cancellationToken: token);
        }
        private void ActivateCamera(CameraType cameraType)
        {
            ResetAllPriority();

            switch(cameraType)
            {
                case CameraType.Game:
                    _gameCamera.Priority = ACTIVE_PRIORITY;
                    break;
                case CameraType.Cinematic:
                    _cinemachineCameras[0].Priority = ACTIVE_PRIORITY;
                    break;
                default:
                    _gameCamera.Priority = ACTIVE_PRIORITY;
                    break;
            }
        }
        private void ResetAllPriority()
        {
            _gameCamera.Priority = INACTIVE_PRIORITY;

            foreach (var camera in _cinemachineCameras)
                camera.Priority = INACTIVE_PRIORITY;
        }
        public void ResetCameraAxes()
        {
            if (_orbitalFollow == null)
                return;

            _orbitalFollow.HorizontalAxis.Value = DEFAULT_HORIZONTAL_AXIS;
            _orbitalFollow.VerticalAxis.Value = DEFAULT_VERTICAL_AXIS;
            _gameCamera.PreviousStateIsValid = false;
        }
    }
}
