namespace GameFrame.Demo
{
    public readonly struct PlayerDamagedEvent
    {
        public int Damage { get; }
        public int RemainingHp { get; }

        public PlayerDamagedEvent(int damage, int remainingHp)
        {
            Damage = damage;
            RemainingHp = remainingHp;
        }
    }

    public readonly struct PlayerHealedEvent
    {
        public int Amount { get; }
        public int CurrentHp { get; }

        public PlayerHealedEvent(int amount, int currentHp)
        {
            Amount = amount;
            CurrentHp = currentHp;
        }
    }

    public readonly struct PlayerDiedEvent { }

    public readonly struct PlayerResetEvent { }
}
