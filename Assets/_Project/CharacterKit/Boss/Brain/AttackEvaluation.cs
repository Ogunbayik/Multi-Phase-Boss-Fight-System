namespace CharacterKit.Boss
{
    public readonly struct AttackEvaluation
    {
        public readonly string Name;
        public readonly float Score;
        public readonly bool IsUsable;

        public AttackEvaluation(string name, float score, bool isUsable)
        {
            Name = name;
            Score = score;
            IsUsable = isUsable;
        }
    }
}