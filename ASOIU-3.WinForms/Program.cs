using ASOIU_Homework_3.Data;

namespace ASOIU_Homework_3.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            using (var context = new AppDbContext())
            {
                DbInitializer.Initialize(context);
            }

            Application.Run(new MainForm());
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Не удалось запустить приложение.\n\n{exception.Message}",
                "Ошибка запуска",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
