using Microsoft.VisualStudio.TestTools.UnitTesting;  
using AlalaevaTasks.Core;
using System;
using System.Linq;
using System.Collections.Generic;

namespace AlalaevaTasks.Tests
{
    [TestClass]  
    public class TaskRepositoryTests
    {
        private TaskRepository _repository;

        [TestInitialize]  
        public void Setup()
        {
            _repository = new TaskRepository();
        }

        [TestMethod]  
        public void Add_ValidTask_AddsSuccessfully()
        {
            var task = new TaskItem("Test Task", "Description", TaskPriority.Средний, DateTime.Now.AddDays(5));

            _repository.Add(task);
            var tasks = _repository.GetAll();

            Assert.AreEqual(1, tasks.Count());  
            Assert.IsTrue(task.Id > 0);  
        }

        [TestMethod]
        public void Add_NullTask_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _repository.Add(null));  
        }

        [TestMethod]
        public void Update_ExistingTask_UpdatesSuccessfully()
        {
            var task = new TaskItem("Original Title", "Description", TaskPriority.Средний, DateTime.Now.AddDays(5));
            _repository.Add(task);
            task.Title = "Updated Title";
            _repository.Update(task);
            var updated = _repository.GetById(task.Id);
            Assert.AreEqual("Updated Title", updated.Title);
        }

        [TestMethod]
        public void Update_NonExistingTask_ThrowsKeyNotFoundException()
        {
            var task = new TaskItem("Test", "Desc", TaskPriority.Низкий, DateTime.Now);
            task.Id = 999;
            Assert.ThrowsException<KeyNotFoundException>(() => _repository.Update(task));  
        }

        [TestMethod]
        public void Delete_ExistingTask_RemovesSuccessfully()
        {
            var task = new TaskItem("Test Task", "Description", TaskPriority.Средний, DateTime.Now.AddDays(5));
            _repository.Add(task);
            _repository.Delete(task.Id);
            var tasks = _repository.GetAll();
            Assert.AreEqual(0, tasks.Count());
        }

        [TestMethod]
        public void GetByStatus_ReturnsCorrectTasks()
        {
            var task1 = new TaskItem("Task 1", "Desc", TaskPriority.Низкий, DateTime.Now);
            var task2 = new TaskItem("Task 2", "Desc", TaskPriority.Средний, DateTime.Now);
            task2.Status = TaskItemStatus.Процесс;

            _repository.Add(task1);
            _repository.Add(task2);

            var newTasks = _repository.GetByStatus(TaskItemStatus.Новая);
            var inProgressTasks = _repository.GetByStatus(TaskItemStatus.Процесс);

            Assert.AreEqual(1, newTasks.Count());
            Assert.AreEqual(1, inProgressTasks.Count());
        }

        [TestMethod]
        public void Search_ReturnsCorrectTasks()
        {
            var task1 = new TaskItem("Important Task", "Contains keyword", TaskPriority.Высокий, DateTime.Now);
            var task2 = new TaskItem("Regular Task", "Description with keyword", TaskPriority.Средний, DateTime.Now);
            var task3 = new TaskItem("Different", "No match", TaskPriority.Низкий, DateTime.Now);

            _repository.Add(task1);
            _repository.Add(task2);
            _repository.Add(task3);

            var results = _repository.Search("keyword");
            Assert.AreEqual(2, results.Count());
        }

        [TestMethod]
        public void SaveAndLoadFromFile_WorksCorrectly()
        {
            var tempFile = System.IO.Path.GetTempFileName();
            var task1 = new TaskItem("Task 1", "Desc 1", TaskPriority.Высокий, DateTime.Now.AddDays(3));
            var task2 = new TaskItem("Task 2", "Desc 2", TaskPriority.Средний, DateTime.Now.AddDays(7));
            _repository.Add(task1);
            _repository.Add(task2);
            _repository.SaveToFile(tempFile);

            var newRepository = new TaskRepository();
            newRepository.LoadFromFile(tempFile);
            var loadedTasks = newRepository.GetAll();
            Assert.AreEqual(2, loadedTasks.Count());
            System.IO.File.Delete(tempFile);
        }

        [TestMethod]
        public void GetNextId_ReturnsIncrementedValue()
        {
            var task1 = new TaskItem("Task 1", "Desc", TaskPriority.Низкий, DateTime.Now);
            var task2 = new TaskItem("Task 2", "Desc", TaskPriority.Средний, DateTime.Now);
            _repository.Add(task1);
            _repository.Add(task2);
            Assert.AreEqual(1, task1.Id);
            Assert.AreEqual(2, task2.Id);
            Assert.AreEqual(3, _repository.GetNextId());
        }

        [TestMethod]
        public void IsOverdue_ReturnsTrue_WhenTaskIsOverdue()
        {
            var task = new TaskItem("Overdue Task", "Desc", TaskPriority.Средний, DateTime.Now.AddDays(-1));
            Assert.IsTrue(task.IsOverdue());  
        }

        [TestMethod]
        public void IsOverdue_ReturnsFalse_WhenTaskIsNotOverdue()
        {
            var task = new TaskItem("Future Task", "Desc", TaskPriority.Средний, DateTime.Now.AddDays(1));
            Assert.IsFalse(task.IsOverdue());  
        }

        [TestMethod]
        public void CompletedAt_IsSet_WhenTaskCompleted()
        {
            var task = new TaskItem("Task", "Desc", TaskPriority.Средний, DateTime.Now);
            _repository.Add(task);
            task.Status = TaskItemStatus.Завершена;
            _repository.Update(task);
            Assert.IsNotNull(task.CompletedAt);  
        }
    }
}