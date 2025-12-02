using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using TaskManager.Data;
using TaskManager.Models;
using TaskStatus = TaskManager.Models.TaskStatus;

namespace TaskManager
{
    public partial class MainWindow : Window
    {
        private readonly AppDbContext _dbContext;

        public MainWindow()
        {
            InitializeComponent();

            _dbContext = new AppDbContext();

            _dbContext.Database.EnsureCreated();
            SeedUsers();
            LoadStatusFilter();
            LoadTasks();
        }

        private void LoadStatusFilter()
        {
            var statuses = new List<string> { "Все" };
            statuses.AddRange(Enum.GetNames(typeof(TaskStatus)));
            StatusFilterCombo.ItemsSource = statuses;
            StatusFilterCombo.SelectedIndex = 0;
        }

        private void LoadTasks()
        {
            var query = _dbContext.Tasks
                                  .OrderByDescending(t => t.CreatedAt)
                                  .AsQueryable();

            var selected = StatusFilterCombo.SelectedItem as string;
            if (!string.IsNullOrEmpty(selected) && selected != "Все")
            {
                if (Enum.TryParse<TaskStatus>(selected, out var status))
                {
                    query = query.Where(t => t.Status == status);
                }
            }

            var tasks = query
                .Select(t => new TaskItem
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    User = t.User
                })
                .ToList();

            TasksDataGrid.ItemsSource = tasks;
        }

        private void SeedUsers()
        {
            if (!_dbContext.Users.Any())
            {
                _dbContext.Users.Add(new User
                {
                    Id = Guid.NewGuid(),
                    Name = "Иван",
                    Email = "ivan@example.com"
                });
                _dbContext.Users.Add(new User
                {
                    Id = Guid.NewGuid(),
                    Name = "Анна",
                    Email = "anna@example.com"
                });
                _dbContext.SaveChanges();
            }
        }

        private void StatusFilterCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            LoadTasks();
        }

        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new TaskWindow(_dbContext);
            var result = window.ShowDialog();

            if (result == true)
            {
                MessageBox.Show("Задача создана.");
                LoadTasks();
            }
        }


        private void EditTaskButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedTask = TasksDataGrid.SelectedItem as TaskItem;
            if (selectedTask == null)
            {
                MessageBox.Show("Выберите задачу для редактирования.");
                return;
            }

            var taskFromDb = _dbContext.Tasks.FirstOrDefault(t => t.Id == selectedTask.Id);
            if (taskFromDb == null)
            {
                MessageBox.Show("Задача не найдена.");
                return;
            }

            var window = new TaskWindow(_dbContext, taskFromDb);
            var result = window.ShowDialog();

            if (result == true)
            {
                MessageBox.Show("Задача обновлена.");
                LoadTasks();
            }
        }


        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedTask = TasksDataGrid.SelectedItem as TaskItem;
            if (selectedTask == null)
            {
                MessageBox.Show("Выберите задачу для удаления.");
                return;
            }

            var task = _dbContext.Tasks.FirstOrDefault(t => t.Id == selectedTask.Id);
            if (task != null)
            {
                _dbContext.Tasks.Remove(task);
                _dbContext.SaveChanges();
                MessageBox.Show("Задача удалена.");
                LoadTasks();
            }
        }
    }
}
