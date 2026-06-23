using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using AlalaevaTasks.Core;

namespace AlalaevaTasks.Desktop.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly TaskRepository _repository;
        private ObservableCollection<TaskItemViewModel> _tasks;
        private ObservableCollection<TaskItemViewModel> _filteredTasks;
        private TaskItemViewModel _selectedTask;
        private string _searchQuery;
        private TaskItemStatus? _selectedStatus;
        private string _newTitle;
        private string _newDescription;
        private TaskPriority _newPriority;
        private DateTime _newDueDate;
        private bool _isEditing;
        private TaskItemViewModel _editingTask;
        private string _statusFilterText;
        private string _currentSortMethod;

        private ObservableCollection<TaskPriority> _priorityItems;
        private ObservableCollection<TaskItemStatus> _statusItems;
        private ObservableCollection<StatusFilterItem> _statusFilterItems;
        private StatusFilterItem _selectedStatusFilter;
        private TaskItemStatus _newStatus;

        private string _editingTitle;
        private string _editingDescription;
        private TaskPriority _editingPriority;
        private DateTime _editingDueDate;
        private TaskItemStatus _editingStatus;

        public MainWindowViewModel()
        {
            _repository = new TaskRepository();
            _tasks = new ObservableCollection<TaskItemViewModel>();
            _filteredTasks = new ObservableCollection<TaskItemViewModel>();
            _newDueDate = DateTime.Now.AddDays(7);
            _selectedStatus = null;
            _currentSortMethod = "none";
            _newStatus = TaskItemStatus.Новая;
            _editingDueDate = DateTime.Now.AddDays(7);

            PriorityItems = new ObservableCollection<TaskPriority>(
                Enum.GetValues(typeof(TaskPriority)).Cast<TaskPriority>()
            );

            StatusItems = new ObservableCollection<TaskItemStatus>(
                Enum.GetValues(typeof(TaskItemStatus)).Cast<TaskItemStatus>()
            );

            StatusFilterItems = new ObservableCollection<StatusFilterItem>
            {
                new StatusFilterItem { DisplayName = "Все задачи", Value = null },
                new StatusFilterItem { DisplayName = "Новая", Value = TaskItemStatus.Новая },
                new StatusFilterItem { DisplayName = "В процессе", Value = TaskItemStatus.Процесс },
                new StatusFilterItem { DisplayName = "Завершена", Value = TaskItemStatus.Завершена }
            };
            SelectedStatusFilter = StatusFilterItems.First();

            AddTaskCommand = new RelayCommand(ExecuteAddTask, CanExecuteAddTask);
            EditTaskCommand = new RelayCommand(ExecuteEditTask, CanExecuteEditTask);
            DeleteTaskCommand = new RelayCommand(ExecuteDeleteTask, CanExecuteDeleteTask);
            CompleteTaskCommand = new RelayCommand(ExecuteCompleteTask, CanExecuteCompleteTask);
            SaveTaskCommand = new RelayCommand(ExecuteSaveTask, CanExecuteSaveTask);
            CancelEditCommand = new RelayCommand(ExecuteCancelEdit);
            RefreshFilterCommand = new RelayCommand(ExecuteRefreshFilter);

            SortByPriorityCommand = new RelayCommand(ExecuteSortByPriority);
            SortByDueDateCommand = new RelayCommand(ExecuteSortByDueDate);
            SortByTitleCommand = new RelayCommand(ExecuteSortByTitle);
            ResetSortCommand = new RelayCommand(ExecuteResetSort);

            LoadTasks();
            ApplyFilters();
        }

        public TaskItemStatus NewStatus
        {
            get => _newStatus;
            set
            {
                _newStatus = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<TaskPriority> PriorityItems
        {
            get => _priorityItems;
            set
            {
                _priorityItems = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<TaskItemStatus> StatusItems
        {
            get => _statusItems;
            set
            {
                _statusItems = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<StatusFilterItem> StatusFilterItems
        {
            get => _statusFilterItems;
            set
            {
                _statusFilterItems = value;
                OnPropertyChanged();
            }
        }

        public StatusFilterItem SelectedStatusFilter
        {
            get => _selectedStatusFilter;
            set
            {
                _selectedStatusFilter = value;
                OnPropertyChanged();
                SelectedStatus = value?.Value;
                ApplyFilters();
            }
        }

        public ObservableCollection<TaskItemViewModel> Tasks
        {
            get => _filteredTasks;
            set
            {
                _filteredTasks = value;
                OnPropertyChanged();
            }
        }

        public TaskItemViewModel SelectedTask
        {
            get => _selectedTask;
            set
            {
                _selectedTask = value;
                OnPropertyChanged();

                (EditTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (CompleteTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                _searchQuery = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public TaskItemStatus? SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                _selectedStatus = value;
                OnPropertyChanged();
                UpdateStatusFilterText();
            }
        }

        public string StatusFilterText
        {
            get => _statusFilterText;
            set
            {
                _statusFilterText = value;
                OnPropertyChanged();
            }
        }

        public string NewTitle
        {
            get => _newTitle;
            set
            {
                _newTitle = value;
                OnPropertyChanged();
                (AddTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string NewDescription
        {
            get => _newDescription;
            set
            {
                _newDescription = value;
                OnPropertyChanged();
            }
        }

        public TaskPriority NewPriority
        {
            get => _newPriority;
            set
            {
                _newPriority = value;
                OnPropertyChanged();
            }
        }

        public DateTime NewDueDate
        {
            get => _newDueDate;
            set
            {
                _newDueDate = value;
                OnPropertyChanged();
            }
        }

        public bool IsEditing
        {
            get => _isEditing;
            set
            {
                _isEditing = value;
                OnPropertyChanged();
                (SaveTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string EditingTitle
        {
            get => _editingTitle;
            set
            {
                _editingTitle = value;
                OnPropertyChanged();
                (SaveTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string EditingDescription
        {
            get => _editingDescription;
            set
            {
                _editingDescription = value;
                OnPropertyChanged();
                (SaveTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public TaskPriority EditingPriority
        {
            get => _editingPriority;
            set
            {
                _editingPriority = value;
                OnPropertyChanged();
                (SaveTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public DateTime EditingDueDate
        {
            get => _editingDueDate;
            set
            {
                _editingDueDate = value;
                OnPropertyChanged();
                (SaveTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public TaskItemStatus EditingStatus
        {
            get => _editingStatus;
            set
            {
                _editingStatus = value;
                OnPropertyChanged();
                (SaveTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand AddTaskCommand { get; }
        public ICommand EditTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand CompleteTaskCommand { get; }
        public ICommand SaveTaskCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand RefreshFilterCommand { get; }

        public ICommand SortByPriorityCommand { get; }
        public ICommand SortByDueDateCommand { get; }
        public ICommand SortByTitleCommand { get; }
        public ICommand ResetSortCommand { get; }

        public int TotalTasks => _tasks.Count;
        public int CompletedTasks => _tasks.Count(t => t.Status == TaskItemStatus.Завершена);
        public int OverdueTasks => _tasks.Count(t => t.IsOverdue);
        public int InProgressTasks => _tasks.Count(t => t.Status == TaskItemStatus.Процесс);
        public int NewTasks => _tasks.Count(t => t.Status == TaskItemStatus.Новая);

        public string StatisticsText =>
            $"📊 Всего: {TotalTasks} | 🆕 Новых: {NewTasks} | 🔄 В работе: {InProgressTasks} | ✅ Завершено: {CompletedTasks} | ⚠️ Просрочено: {OverdueTasks}";

        private void LoadTasks()
        {
            try
            {
                var tasks = _repository.GetAll();
                _tasks.Clear();
                foreach (var task in tasks)
                {
                    _tasks.Add(new TaskItemViewModel(task));
                }
                OnPropertyChanged(nameof(StatisticsText));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке задач: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            var filtered = _tasks.AsEnumerable();

            if (_selectedStatus.HasValue)
            {
                filtered = filtered.Where(t => t.Status == _selectedStatus.Value);
            }

            if (!string.IsNullOrWhiteSpace(_searchQuery))
            {
                filtered = filtered.Where(t =>
                    t.Title.Contains(_searchQuery, StringComparison.OrdinalIgnoreCase) ||
                    (t.Description != null && t.Description.Contains(_searchQuery, StringComparison.OrdinalIgnoreCase))
                );
            }

            filtered = ApplySorting(filtered);

            Tasks.Clear();
            foreach (var task in filtered)
            {
                Tasks.Add(task);
            }
        }

        private IEnumerable<TaskItemViewModel> ApplySorting(IEnumerable<TaskItemViewModel> items)
        {
            return _currentSortMethod switch
            {
                "priority" => items.OrderByDescending(t => t.Priority).ThenBy(t => t.DueDate),
                "duedate" => items.OrderBy(t => t.DueDate),
                "title" => items.OrderBy(t => t.Title),
                _ => items.OrderBy(t => t.DueDate)
            };
        }

        private void UpdateStatusFilterText()
        {
            StatusFilterText = _selectedStatus.HasValue ?
                $"Фильтр: {GetStatusDisplayName(_selectedStatus.Value)}" :
                "Все задачи";
        }

        private string GetStatusDisplayName(TaskItemStatus status)
        {
            return status switch
            {
                TaskItemStatus.Новая => "Новая",
                TaskItemStatus.Процесс => "В процессе",
                TaskItemStatus.Завершена => "Завершена",
                _ => status.ToString()
            };
        }

        private bool CanExecuteAddTask()
        {
            return !string.IsNullOrWhiteSpace(NewTitle) && NewDueDate >= DateTime.Today;
        }

        private void ExecuteAddTask()
        {
            try
            {
                var task = new TaskItem(
                    NewTitle ?? string.Empty,
                    NewDescription ?? string.Empty,
                    NewPriority,
                    NewDueDate
                );
                task.Status = NewStatus;

                _repository.Add(task);
                _tasks.Add(new TaskItemViewModel(task));

                NewTitle = string.Empty;
                NewDescription = string.Empty;
                NewPriority = TaskPriority.Средний;
                NewStatus = TaskItemStatus.Новая;
                NewDueDate = DateTime.Now.AddDays(7);

                ApplyFilters();
                OnPropertyChanged(nameof(StatisticsText));
                MessageBox.Show("Задача успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении задачи: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanExecuteEditTask()
        {
            return SelectedTask != null && !_isEditing;
        }

        private void ExecuteEditTask()
        {
            if (SelectedTask != null)
            {
                StartEditing(SelectedTask);
            }
        }

        private void StartEditing(TaskItemViewModel task)
        {
            IsEditing = true;
            EditingTitle = task.Title;
            EditingDescription = task.Description;
            EditingPriority = task.Priority;
            EditingDueDate = task.DueDate;
            EditingStatus = task.Status;

            _editingTask = task;

            (SaveTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        private bool CanExecuteDeleteTask()
        {
            return SelectedTask != null;
        }

        private void ExecuteDeleteTask()
        {
            if (SelectedTask == null) return;

            var result = MessageBox.Show($"Удалить задачу \"{SelectedTask.Title}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var taskId = SelectedTask.Id;
                    _repository.Delete(taskId);

                    var taskToRemove = SelectedTask;
                    _tasks.Remove(taskToRemove);
                    _filteredTasks.Remove(taskToRemove);

                    if (_isEditing && _editingTask == taskToRemove)
                    {
                        IsEditing = false;
                        _editingTask = null;
                        (SaveTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
                    }

                    OnPropertyChanged(nameof(StatisticsText));
                    MessageBox.Show("Задача удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении задачи: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private bool CanExecuteCompleteTask()
        {
            return SelectedTask != null && SelectedTask.Status != TaskItemStatus.Завершена;
        }

        private void ExecuteCompleteTask()
        {
            if (SelectedTask == null) return;

            try
            {
                var task = SelectedTask.GetTaskItem();
                task.Status = TaskItemStatus.Завершена;
                _repository.Update(task);

                var updatedViewModel = new TaskItemViewModel(task);
                var index = _tasks.IndexOf(SelectedTask);
                if (index >= 0)
                {
                    _tasks[index] = updatedViewModel;
                }

                ApplyFilters();
                OnPropertyChanged(nameof(StatisticsText));
                MessageBox.Show($"Задача \"{task.Title}\" завершена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при завершении задачи: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanExecuteSaveTask()
        {
            return IsEditing &&
                   !string.IsNullOrWhiteSpace(EditingTitle) &&
                   EditingDueDate >= DateTime.Today;
        }

        private void ExecuteSaveTask()
        {
            try
            {
                var task = _editingTask.GetTaskItem();
                task.Title = EditingTitle ?? string.Empty;
                task.Description = EditingDescription ?? string.Empty;
                task.Priority = EditingPriority;
                task.DueDate = EditingDueDate;
                task.Status = EditingStatus;

                _repository.Update(task);

                var updatedViewModel = new TaskItemViewModel(task);
                var index = _tasks.IndexOf(_editingTask);
                if (index >= 0)
                {
                    _tasks[index] = updatedViewModel;
                }

                IsEditing = false;
                _editingTask = null;
                ApplyFilters();
                OnPropertyChanged(nameof(StatisticsText));

                (SaveTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (EditTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();

                MessageBox.Show("Задача обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении задачи: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteCancelEdit()
        {
            IsEditing = false;
            _editingTask = null;
            (SaveTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        private void ExecuteRefreshFilter()
        {
            SelectedStatus = null;
            SearchQuery = string.Empty;
            SelectedStatusFilter = StatusFilterItems.First();
            ApplyFilters();
        }

        private void ExecuteSortByPriority()
        {
            _currentSortMethod = "priority";
            ApplyFilters();
            MessageBox.Show("Сортировка по приоритету применена!", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExecuteSortByDueDate()
        {
            _currentSortMethod = "duedate";
            ApplyFilters();
            MessageBox.Show("Сортировка по сроку выполнения применена!", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExecuteSortByTitle()
        {
            _currentSortMethod = "title";
            ApplyFilters();
            MessageBox.Show("Сортировка по названию применена!", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExecuteResetSort()
        {
            _currentSortMethod = "none";
            ApplyFilters();
            MessageBox.Show("Сортировка сброшена!", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void SaveTasksToFile(string filePath)
        {
            try
            {
                var tasks = _tasks.Select(vm => vm.GetTaskItem()).ToList();
                var tempRepository = new TaskRepository();
                foreach (var task in tasks)
                {
                    tempRepository.Add(task);
                }
                tempRepository.SaveToFile(filePath);
                MessageBox.Show($"Задачи сохранены в файл: {filePath}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void LoadTasksFromFile(string filePath)
        {
            try
            {
                _repository.LoadFromFile(filePath);
                LoadTasks();
                ApplyFilters();
                OnPropertyChanged(nameof(StatisticsText));
                MessageBox.Show($"Задачи загружены из файла: {filePath}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class StatusFilterItem
    {
        public string DisplayName { get; set; }
        public TaskItemStatus? Value { get; set; }

        public override string ToString()
        {
            return DisplayName;
        }
    }
}