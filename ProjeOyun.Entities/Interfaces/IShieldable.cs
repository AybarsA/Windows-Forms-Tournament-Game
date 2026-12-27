namespace ProjeOyun.Entities.Interfaces
{
    public interface IShieldable
    {
        int ShieldPoints { get; set; }

        string ActivateShield();
    }
}
