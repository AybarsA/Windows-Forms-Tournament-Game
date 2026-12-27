namespace ProjeOyun.Entities.Interfaces
{
    public interface ISpellCaster
    {
        int Mana { get; }

        int MaxMana { get; }

        bool HasEnoughMana(int cost);

        void RestoreMana(int amount);
    }
}
