using ProjeOyun.Entities.Models.Abstract;

namespace ProjeOyun.Entities.Interfaces
{
    public interface IHealable
    {
        string Heal(Character target);
    }
}
