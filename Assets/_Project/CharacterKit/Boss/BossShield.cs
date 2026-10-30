using UnityEngine;

namespace CharacterKit.Boss
{
    // Boss'un etrafındaki kalkan: görünür olur ve oyuncunun girmesini engeller.
    // Bu bileşen, kalkan küresinin (MeshRenderer ve SphereCollider içeren obje) üzerinde durur.
    public class BossShield : MonoBehaviour
    {
        private Renderer _renderer;
        private Collider _barrier;
        private CharacterController _owner;

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            _barrier = GetComponent<Collider>();
            _owner = GetComponentInParent<CharacterController>();

            SetActive(false);
        }

        public void SetActive(bool active)
        {
            _renderer.enabled = active;
            _barrier.enabled = active;

            // Boss kendi kalkanına takılmasın. Collider kapanıp açılınca bu ayar sıfırlandığı için her açılışta yenilenir.
            if (active && _owner != null)
                Physics.IgnoreCollision(_owner, _barrier, true);
        }
    }
}