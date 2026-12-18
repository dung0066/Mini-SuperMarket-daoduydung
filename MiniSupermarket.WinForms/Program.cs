namespace MiniSupermarket.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        while (true)
        {
            using (var login = new FormLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;
            }

            using var main = new FormCategoryManagement();
            Application.Run(main);
            ApiClientService.Logout();

            if (!main.ChangeAccountRequested)
                return;
        }
    }
}
