using System;
using System.Linq;
using System.Windows;
using TaskManager.Data;
using TaskManager.Models;
using TaskStatus = TaskManager.Models.TaskStatus;

namespace TaskManager
{
    public partial class TaskWindow : Window
    {
        private readonly AppDbContext _dbContext;
        private readonly TaskItem _task;

        public TaskWindow(AppDbContext dbContext, TaskItem task = null)
        {
            InitializeComponent();

            _dbContext = dbContext;
            _task = task;

            LoadStatuses();
            LoadUsers();
            LoadTaskData();
        }

        private void LoadStatuses()
        {
            StatusComboBox.ItemsSource = Enum.GetValues(typeof(TaskStatus));
        }

        private void LoadUsers()
        {
            var users = _dbContext.Users
                                  .OrderBy(u => u.Name)
                                  .ToList();
            UserComboBox.ItemsSource = users;
        }

        private void LoadTaskData()
        {
            if (_task == null)
            {
                StatusComboBox.SelectedItem = TaskStatus.New;
            }
            else
            {
                TitleTextBox.Text = _task.Title;
                DescriptionTextBox.Text = _task.Description;
                StatusComboBox.SelectedItem = _task.Status;

                if (_task.UserId != null)
                {
                    UserComboBox.SelectedItem =
                        _dbContext.Users.FirstOrDefault(u => u.Id == _task.UserId);
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var title = TitleTextBox.Text?.Trim();
            if (string.IsNullOrWhiteSpace(title) || title.Length < 3 || title.Length > 50)
            {
                MessageBox.Show("Название должно быть от 3 до 50 символов.");
                return;
            }

            var description = DescriptionTextBox.Text?.Trim();
            if (description != null && description.Length > 255)
            {
                MessageBox.Show("Описание не должно превышать 255 символов.");
                return;
            }

            var status = (TaskStatus)StatusComboBox.SelectedItem;
            var selectedUser = UserComboBox.SelectedItem as User;

            if (_task == null)
            {
                var newTask = new TaskItem
                {
                    Id = Guid.NewGuid(),
                    Title = title,
                    Description = description,
                    Status = status,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    UserId = selectedUser?.Id
                };

                _dbContext.Tasks.Add(newTask);
            }
            else
            {
                var taskFromDb = _dbContext.Tasks.FirstOrDefault(t => t.Id == _task.Id);
                if (taskFromDb == null)
                {
                    MessageBox.Show("Задача не найдена в базе.");
                    return;
                }

                taskFromDb.Title = title;
                taskFromDb.Description = description;
                taskFromDb.Status = status;
                taskFromDb.UpdatedAt = DateTime.Now;
                taskFromDb.UserId = selectedUser?.Id;
            }

            _dbContext.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
