using System.Windows;

namespace PickMeToDo
{
    /// <summary>
    /// Точка входа приложения. Сначала показываем окно авторизации,
    /// а главное окно открываем только после успешного входа или регистрации.
    /// </summary>
    public partial class App : Application
    {
        User user;
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Пока пользователь авторизуется, не закрываем приложение
            // автоматически при закрытии окна входа.
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            //создаем экземпляр юзера
            user = new User();

            // Показываем окно авторизации в модальном режиме.
            LoginWindow loginWindow = new LoginWindow(ref user);
            bool? loginResult = loginWindow.ShowDialog();
            user = loginWindow.user;

            // Если пользователь вошёл, создаём главное окно приложения.
            if (loginResult == true)
            {
                MainWindow mainWindow = new MainWindow(user);
                mainWindow.Title = "PickMeToDo — " + loginWindow.AuthorizedUserName;
                this.MainWindow = mainWindow;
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
