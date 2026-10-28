namespace CharacterKit.Boss
{
    public interface IAttackStrategy
    {
        // Mesafe ve bekleme süresi gibi kurallar burada kontrol edilir.
        bool CanUse(BossBase boss);

        // Saldırı başlar: uyarı verilir, sayaçlar sıfırlanır.
        void Begin(BossBase boss);

        // Her karede çağrılır. Saldırı bittiğinde true döner.
        bool Tick(BossBase boss, float deltaTime);

        // Saldırı bittiğinde ya da yarıda kesildiğinde çağrılır. Bekleme süresi burada başlar.
        void End(BossBase boss);
    }
}