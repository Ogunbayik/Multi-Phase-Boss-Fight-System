using System;
using UnityEngine;

namespace CharacterKit.Boss
{
    [Serializable]
    public class AttackWeight
    {
        [Header("Attack Settings")]
        [SerializeField] private BossAttackType _type;
        [SerializeField] private float _weight = 1f;

        public BossAttackType Type => _type;
        public float Weight => _weight;
    }
}