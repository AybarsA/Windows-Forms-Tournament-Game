using ProjeOyun.Business.Services;

namespace ProjeOyun
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            LanguageManager.EnsureInitialized();
            Application.Run(new LanguageSelectForm());
        }
    }
}
