using UnityEngine;

namespace CharacterKit.Game
{
    public class Spike : MonoBehaviour
    {
        private const string CLOSED_HASH = "Closed";

        private Animator _animator;

        private void Awake() => _animator = GetComponent<Animator>();
        public void CloseImmediate() => _animator.SetTrigger(CLOSED_HASH);
    }
}
