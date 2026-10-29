namespace CharacterKit.Boss
{
    public interface IAttackStrategy
    {
        string Name { get; }
        BossAttackType Type { get; }
        bool CanUse(BossBase boss);
        float Score(BossBase boss);
        void Begin(BossBase boss);
        bool Tick(BossBase boss, float deltaTime);
        void End(BossBase boss);
    }
}