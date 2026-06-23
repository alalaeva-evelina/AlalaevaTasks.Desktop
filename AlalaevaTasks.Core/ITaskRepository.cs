using System.Collections.Generic;

namespace AlalaevaTasks.Core
{
    public interface ITaskRepository
    {
        void Add(TaskItem task);
        void Update(TaskItem task);
        void Delete(int id);
        TaskItem GetById(int id);
        IEnumerable<TaskItem> GetAll();
        IEnumerable<TaskItem> GetByStatus(TaskItemStatus status);  
        IEnumerable<TaskItem> Search(string query);
        void SaveToFile(string filePath);
        void LoadFromFile(string filePath);
        int GetNextId();
    }
}