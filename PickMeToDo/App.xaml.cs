using System.Windows;

namespace PickMeToDo
{
    /// <summary>
    /// Точка входа приложения. Сначала показываем окно авторизации,
    /// а главное окно открываем только после успешного входа или регистрации.
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Показываем окно авторизации в модальном режиме.
            LoginWindow loginWindow = new LoginWindow();
            bool? loginResult = loginWindow.ShowDialog();

            // Если пользователь вошёл, создаём главное окно приложения.
            if (loginResult == true)
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Title = "PickMeToDo — " + loginWindow.AuthorizedUserName;
                MainWindow = mainWindow;
                mainWindow.Show();
            }
            else
            {
                // Если окно входа закрыли крестиком, завершаем приложение.
                Shutdown();
            }
        }
    }
}
