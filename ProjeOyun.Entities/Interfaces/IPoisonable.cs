using ProjeOyun.Entities.Models.Abstract;

namespace ProjeOyun.Entities.Interfaces
{
    public interface IPoisonable
    {
        string ApplyPoison(Character target);
    }
}
