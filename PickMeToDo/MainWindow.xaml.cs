using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PickMeToDo
{
    // Небольшая модель для отображения строк в интерфейсе.
    // При подключении БД её можно заполнять данными из существующего класса Task.
    public class TaskView : INotifyPropertyChanged
    {
        private bool _isDone;
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public bool IsDone
        {
            get { return _isDone; }
            set { _isDone = value; OnPropertyChanged("IsDone"); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(name));
        }
    }

    public partial class MainWindow : Window
    {
        private ObservableCollection<TaskView> _tasks = new ObservableCollection<TaskView>();
        private string _currentFilter = "Все";

        User current_user; //текущий пользователь

        // Подготавливаем окно: задаём текущую дату, источник данных списка и счётчики.
        public MainWindow(User user)
        {
            InitializeComponent();
            DateText.Text = DateTime.Now.ToString("dddd, d MMMM").ToUpper();
            TasksList.ItemsSource = _tasks;
            UpdateCounters();
            current_user = user;
        }

        // Открываем форму создания задачи и добавляем результат в коллекцию.
        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new TaskDialog();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                _tasks.Add(new TaskView
                {
                    Title = dialog.TaskTitle,
                    Description = dialog.TaskDescription,
                    Category = dialog.TaskCategory,
                    IsDone = false
                });
                ApplyFilters();
                UpdateCounters();
            }
        }

        // Получаем выбранную задачу и передаём её данные в форму редактирования.
        private void EditTask_Click(object sender, RoutedEventArgs e)
        {
            var task = (sender as FrameworkElement).DataContext as TaskView;
            if (task == null) return;

            var dialog = new TaskDialog(task.Title, task.Description, task.Category);
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                task.Title = dialog.TaskTitle;
                task.Description = dialog.TaskDescription;
                task.Category = dialog.TaskCategory;
                ApplyFilters();
            }
        }

        // Удаляем задачу из отображаемой коллекции после подтверждения пользователя.
        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            var task = (sender as FrameworkElement).DataContext as TaskView;
            if (task == null) return;
            if (MessageBox.Show("Удалить задачу «" + task.Title + "»?", "PickMeToDo",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _tasks.Remove(task);
                UpdateCounters();
            }
        }

        // Обновляем статистику, когда пользователь отмечает задачу выполненной или активной.
        private void TaskDone_Changed(object sender, RoutedEventArgs e)
        {
            UpdateCounters();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CategoryFilter.SelectedItem is ComboBoxItem)
                ApplyFilters();
        }

        // Фильтруем задачи одновременно по поисковой строке, категории и выбранному разделу.
        private void ApplyFilters()
        {
            if (TasksList == null) return;
            string search = SearchBox == null ? "" : SearchBox.Text.Trim().ToLower();
            string category = "Все категории";
            if (CategoryFilter != null && CategoryFilter.SelectedItem is ComboBoxItem)
                category = (CategoryFilter.SelectedItem as ComboBoxItem).Content.ToString();

            var filtered = _tasks.Where(t =>
                (string.IsNullOrEmpty(search) ||
                 (t.Title ?? "").ToLower().Contains(search) ||
                 (t.Description ?? "").ToLower().Contains(search)) &&
                (category == "Все категории" || t.Category == category) &&
                (_currentFilter == "Все" ||
                 (_currentFilter == "Важное" && t.Category == "Личное") ||
                 (_currentFilter == "Выполненные" && t.IsDone) ||
                 (_currentFilter == "Активные" && !t.IsDone))).ToList();

            TasksList.ItemsSource = filtered;
        }

        // Пересчитываем количество всех, активных и выполненных задач.
        private void UpdateCounters()
        {
            if (TotalCount == null) return;
            TotalCount.Text = _tasks.Count.ToString();
            ActiveCount.Text = _tasks.Count(t => !t.IsDone).ToString();
            DoneCount.Text = _tasks.Count(t => t.IsDone).ToString();
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = "Все";
            SectionTitle.Text = "Мои задачи";
            ApplyFilters();
        }
        private void AllTasks_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = "Все";
            SectionTitle.Text = "Все задачи";
            ApplyFilters();
        }
        private void Important_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = "Важное";
            SectionTitle.Text = "Важное";
            ApplyFilters();
        }
        private void Completed_Click(object sender, RoutedEventArgs e)
        {
            _currentFilter = "Выполненные";
            SectionTitle.Text = "Выполненные задачи";
            ApplyFilters();
        }
    }

    // Простое отдельное окно добавления/редактирования задачи.
    public class TaskDialog : Window
    {
        private TextBox _titleBox;
        private TextBox _descriptionBox;
        private ComboBox _categoryBox;

        public string TaskTitle { get { return _titleBox.Text.Trim(); } }
        public string TaskDescription { get { return _descriptionBox.Text.Trim(); } }
        public string TaskCategory
        {
            get { return (_categoryBox.SelectedItem as ComboBoxItem).Content.ToString(); }
        }

        public TaskDialog(string title = "", string description = "", string category = "Учёба")
        {
            Title = "Моя задача";
            Width = 420;
            Height = 410;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = System.Windows.Media.Brushes.White;
            FontFamily = new System.Windows.Media.FontFamily("Segoe UI");

            var panel = new StackPanel { Margin = new Thickness(25) };
            panel.Children.Add(new TextBlock
            {
                Text = "Добавить задачу ♡", FontSize = 21, FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(72, 83, 101)),
                Margin = new Thickness(0, 0, 0, 18)
            });

            panel.Children.Add(new TextBlock { Text = "Название", Margin = new Thickness(0, 0, 0, 5) });
            _titleBox = new TextBox { Text = title, Margin = new Thickness(0, 0, 0, 13) };
            panel.Children.Add(_titleBox);

            panel.Children.Add(new TextBlock { Text = "Описание", Margin = new Thickness(0, 0, 0, 5) });
            _descriptionBox = new TextBox
            {
                Text = description, Height = 75, AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap, VerticalContentAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 0, 0, 13)
            };
            panel.Children.Add(_descriptionBox);

            panel.Children.Add(new TextBlock { Text = "Категория", Margin = new Thickness(0, 0, 0, 5) });
            _categoryBox = new ComboBox { Margin = new Thickness(0, 0, 0, 22) };
            _categoryBox.Items.Add(new ComboBoxItem { Content = "Учёба" });
            _categoryBox.Items.Add(new ComboBoxItem { Content = "Работа" });
            _categoryBox.Items.Add(new ComboBoxItem { Content = "Личное" });
            foreach (ComboBoxItem item in _categoryBox.Items)
                if (item.Content.ToString() == category) _categoryBox.SelectedItem = item;
            if (_categoryBox.SelectedIndex < 0) _categoryBox.SelectedIndex = 0;
            panel.Children.Add(_categoryBox);

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var cancel = new Button { Content = "Отмена", Padding = new Thickness(15, 9, 15, 9), Margin = new Thickness(0, 0, 8, 0) };
            cancel.Click += delegate { DialogResult = false; };
            var save = new Button
            {
                Content = "Сохранить", Padding = new Thickness(16, 9, 16, 9),
                Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(232, 143, 182)),
                Foreground = System.Windows.Media.Brushes.White, BorderThickness = new Thickness(0)
            };
            save.Click += delegate
            {
                if (string.IsNullOrWhiteSpace(TaskTitle))
                {
                    MessageBox.Show("Напиши название задачи.", "PickMeToDo",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                DialogResult = true;
            };
            buttons.Children.Add(cancel);
            buttons.Children.Add(save);
            panel.Children.Add(buttons);
            Content = panel;
        }
    }
}
