using Chef.Services;
namespace Chef.Presentation;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var instance = new Mutex(true, @"Local\ChefLab6", out bool isFirstInstance);
        if (!isFirstInstance)
        {
            MessageBox.Show("Приложение «Шеф-повар» уже запущено.", "Шеф-повар");
            return;
        }
        Application.ThreadException += (_, e) => MessageBox.Show(e.Exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        Application.Run(new MainForm(ChefServiceFactory.Create()));
    }
}
