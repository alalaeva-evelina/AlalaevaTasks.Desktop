using System;
using AlalaevaTasks.Core;

namespace AlalaevaTasks.Desktop.ViewModels
{
    public class TaskItemViewModel
    {
        private readonly TaskItem _task;

        public TaskItemViewModel(TaskItem task)
        {
            _task = task ?? throw new ArgumentNullException(nameof(task));
        }

        public int Id => _task.Id;
        public string Title => _task.Title ?? string.Empty;
        public string Description => _task.Description ?? string.Empty;
        public TaskPriority Priority => _task.Priority;
        public DateTime DueDate => _task.DueDate;
        public TaskItemStatus Status => _task.Status;
        public bool IsOverdue => _task.IsOverdue();

        public string StatusDisplay => Status switch
        {
            TaskItemStatus.Новая => "Новая",
            TaskItemStatus.Процесс => "В процессе",
            TaskItemStatus.Завершена => "Завершена",
            _ => Status.ToString()
        };

        public string PriorityDisplay => Priority switch
        {
            TaskPriority.Низкий => "🟢 Низкий",
            TaskPriority.Средний => "🔵 Средний",
            TaskPriority.Высокий => "🔶 Высокий",
            TaskPriority.Критический => "🔴 Критический",
            _ => Priority.ToString()
        };

        public string OverdueDisplay => IsOverdue ? "⚠️ Просрочено" : "✅ В срок";
        public string DueDateDisplay => DueDate.ToString("dd.MM.yyyy");

        public TaskItem GetTaskItem() => _task;
    }
}