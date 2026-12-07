using UnityEngine;
using CharacterKit.Boss;
using DG.Tweening;

namespace CharacterKit.Game
{
    public class EnvironmentController : MonoBehaviour
    {
        [Header("Boss References")]
        [SerializeField] private BossBase _boss;


        [Header("Room References")]
        [SerializeField] private GameObject _fireBraziers;


        [Header("Arena References")]
        [SerializeField] private Spike _spike;


        [Header("Light References")]
        [SerializeField] private Light _sunLight;
        [SerializeField] private Light _roomLight;


        private void Awake()
        {
            if (_boss == null)
                _boss = FindAnyObjectByType<BossBase>();
        }
        private void Start()
        {
            _sunLight.gameObject.SetActive(false);
            _fireBraziers.SetActive(true);
        }
        public void EnterCutscene()
        {
            _sunLight.gameObject.SetActive(true);
        }
        public void ExitCutscene()
        {
            _spike.CloseImmediate();
            _fireBraziers.SetActive(false);
            _roomLight.gameObject.SetActive(false);
        }
        
    }
}
