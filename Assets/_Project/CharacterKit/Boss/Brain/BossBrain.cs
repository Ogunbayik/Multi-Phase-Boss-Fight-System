using System.Collections.Generic;

namespace CharacterKit.Boss
{
    public class BossBrain
    {
        private readonly IReadOnlyList<IAttackStrategy> _attacks;
        private readonly float _minScore;
        private readonly float _repeatPenalty;
        private readonly List<AttackEvaluation> _evaluations = new List<AttackEvaluation>();

        private IAttackStrategy _lastChosen;

        public BossBrain(IReadOnlyList<IAttackStrategy> attacks, float minScore, float repeatPenalty)
        {
            _attacks = attacks;
            _minScore = minScore;
            _repeatPenalty = repeatPenalty;
        }

        public IReadOnlyList<AttackEvaluation> Evaluations => _evaluations;
        public string LastChosenName => _lastChosen != null ? _lastChosen.Name : string.Empty;

        // En yüksek puanlı saldırıyı döndürür. Hiçbiri eşiği geçmezse null.
        public IAttackStrategy Decide(BossBase boss)
        {
            _evaluations.Clear();

            IAttackStrategy best = null;
            float bestScore = _minScore;

            for (int i = 0; i < _attacks.Count; i++)
            {
                IAttackStrategy attack = _attacks[i];
                bool usable = attack.CanUse(boss);
                float score = usable ? attack.Score(boss) : 0f;

                // Çeşitlilik: arka arkaya aynı saldırının seçilmesi cezalandırılır.
                if (attack == _lastChosen) score *= _repeatPenalty;

                _evaluations.Add(new AttackEvaluation(attack.Name, score, usable));

                if (score > bestScore)
                {
                    best = attack;
                    bestScore = score;
                }
            }

            if (best != null) _lastChosen = best;

            return best;
        }
    }
}