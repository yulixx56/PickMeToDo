using System;
using System.Collections.Generic;
using System.Windows;

namespace PickMeToDo
{
    /// <summary>
    /// Окно входа и регистрации пользователей.
    /// Для демонстрационной версии аккаунты хранятся в оперативной памяти.
    /// После закрытия приложения список зарегистрированных аккаунтов очищается.
    /// </summary>
    public partial class LoginWindow : Window
    {
        // Временное хранилище пользователей: логин -> пароль и имя.
        // Здесь не используется база данных, поскольку по условию достаточно показать авторизацию.
        private static readonly Dictionary<string, AccountInfo> Accounts = new Dictionary<string, AccountInfo>(StringComparer.OrdinalIgnoreCase);

        // Имя пользователя, которое можно показать в главном окне после входа.
        public string AuthorizedUserName { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();

            // Добавляем тестовую учётную запись, чтобы можно было сразу проверить вход.
            if (!Accounts.ContainsKey("student"))
                Accounts.Add("student", new AccountInfo("12345", "Студент"));
        }

        // Проверяем введённые логин и пароль и разрешаем открыть список задач.
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = LoginPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                LoginMessage.Text = "Заполни логин и пароль.";
                return;
            }

            AccountInfo account;
            if (Accounts.TryGetValue(login, out account) && account.Password == password)
            {
                AuthorizedUserName = account.Name;
                DialogResult = true; // Сигнализируем App.xaml.cs, что авторизация прошла успешно.
            }
            else
            {
                LoginMessage.Text = "Неверный логин или пароль. Попробуй ещё раз.";
            }
        }

        // Регистрируем пользователя в локальном списке и сразу выполняем вход.
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string login = RegisterLoginTextBox.Text.Trim();
            string password = RegisterPasswordBox.Password;
            string repeatedPassword = RepeatPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                RegisterMessage.Text = "Пожалуйста, заполни все поля.";
                return;
            }

            if (password.Length < 4)
            {
                RegisterMessage.Text = "Пароль должен содержать минимум 4 символа.";
                return;
            }

            if (password != repeatedPassword)
            {
                RegisterMessage.Text = "Пароли не совпадают.";
                return;
            }

            if (Accounts.ContainsKey(login))
            {
                RegisterMessage.Text = "Такой логин уже занят.";
                return;
            }

            Accounts.Add(login, new AccountInfo(password, name));
            AuthorizedUserName = name;
            MessageBox.Show("Аккаунт успешно создан! Добро пожаловать, " + name + "!", "PickMeToDo",
                MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        // Переключаем видимость двух форм, не открывая дополнительных окон.
        private void ShowRegister_Click(object sender, RoutedEventArgs e)
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            RegisterPanel.Visibility = Visibility.Visible;
            LoginMessage.Text = string.Empty;
        }

        private void ShowLogin_Click(object sender, RoutedEventArgs e)
        {
            RegisterPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
            RegisterMessage.Text = string.Empty;
        }

        // Вспомогательный класс с данными одной учётной записи.
        private class AccountInfo
        {
            public string Password { get; private set; }
            public string Name { get; private set; }

            public AccountInfo(string password, string name)
            {
                Password = password;
                Name = name;
            }
        }
    }
}
