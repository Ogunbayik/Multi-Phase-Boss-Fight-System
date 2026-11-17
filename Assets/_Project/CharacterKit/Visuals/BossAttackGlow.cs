using CharacterKit.Boss;
using CharacterKit.Core;
using UnityEngine;

namespace CharacterKit.Visuals
{
    [DefaultExecutionOrder(100)]
    public class BossAttackGlow : MonoBehaviour
    {
        private BossBase _boss;

        [Header("VFX References")]
        [SerializeField] private GameObject _glow;

        private void Awake()
        {
            if (_boss == null)
                _boss = GetComponentInParent<BossBase>();

            _glow.SetActive(false);
        }
        private void OnEnable() => _boss.StateMachine.OnStateChanged += HandleStateChanged;
        private void OnDisable() => _boss.StateMachine.OnStateChanged -= HandleStateChanged;
        private void HandleStateChanged(IState previous, IState next)
        {
            _glow.SetActive(next == _boss.Attack);
            
        }
    }
}
