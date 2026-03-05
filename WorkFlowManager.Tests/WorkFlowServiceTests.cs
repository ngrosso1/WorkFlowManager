using Xunit;
using WorkFlowManager.Data;
using WorkFlowManager.Models;

namespace WorkFlowManager.Tests
{
    public class WorkFlowServiceTests
    {
        private readonly string _testConnectionString = "Server=localhost\\SQLEXPRESS;Database=WorkFlowManagerDB;Integrated Security=True;TrustServerCertificate=True;";

        [Fact]
        public void AddTask_WithValidData_ShouldNotThrowException()
        {
            // Arrange
            var repository = new TaskRepo(_testConnectionString);
            var task = new Models.Task
            {
                Title = "Test Task",
                Description = "Test Description",
                CategoryId = 1,
                DueDate = DateTime.Now.AddDays(7),
                IsCompleted = false,
                CreatedDate = DateTime.Now
            };

            // Act & Assert
            var exception = Record.Exception(() => repository.AddTask(task));
            Assert.Null(exception);
        }

        [Fact]
        public void AddTask_WithNullTask_ShouldThrowArgumentNullException()
        {
            // Arrange
            var repository = new TaskRepo(_testConnectionString);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => repository.AddTask(null));
        }

        [Fact]
        public void AddTask_WithEmptyTitle_ShouldThrowArgumentException()
        {
            // Arrange
            var repository = new TaskRepo(_testConnectionString);
            var task = new Models.Task
            {
                Title = "",
                CategoryId = 1,
                DueDate = DateTime.Now.AddDays(7)
            };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => repository.AddTask(task));
        }

        [Fact]
        public void GetPendingTasks_ShouldReturnOnlyIncompleteTasks()
        {
            // Arrange
            var repository = new TaskRepo(_testConnectionString);

            // Act
            var pendingTasks = repository.GetPendingTasks();

            // Assert
            Assert.All(pendingTasks, task => Assert.False(task.IsCompleted));
        }

        [Fact]
        public void GetOverdueTasks_ShouldReturnOnlyOverdueTasks()
        {
            // Arrange
            var repository = new TaskRepo(_testConnectionString);

            // Act
            var overdueTasks = repository.GetOverdueTasks();

            // Assert
            Assert.All(overdueTasks, task =>
            {
                Assert.False(task.IsCompleted);
                Assert.True(task.DueDate < DateTime.Now);
            });
        }

        [Fact]
        public void GetTasksByCategory_ShouldReturnTasksInCategory()
        {
            // Arrange
            var repository = new TaskRepo(_testConnectionString);
            int categoryId = 1;

            // Act
            var tasks = repository.GetTasksByCategory(categoryId);

            // Assert
            Assert.All(tasks, task => Assert.Equal(categoryId, task.CategoryId));
        }

        [Fact]
        public void Constructor_WithNullConnectionString_ShouldThrowArgumentException()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => new TaskRepo(null));
        }

        [Fact]
        public void Constructor_WithEmptyConnectionString_ShouldThrowArgumentException()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => new TaskRepo(""));
        }

        [Fact]
        public void UpdateTask_WithNullTask_ShouldThrowArgumentNullException()
        {
            // Arrange
            var repository = new TaskRepo(_testConnectionString);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => repository.UpdateTask(null));
        }

        [Fact]
        public void UpdateTask_WithEmptyTitle_ShouldThrowArgumentException()
        {
            // Arrange
            var repository = new TaskRepo(_testConnectionString);
            var task = new Models.Task
            {
                TaskId = 1,
                Title = "",
                CategoryId = 1,
                DueDate = DateTime.Now.AddDays(7)
            };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => repository.UpdateTask(task));
        }
    }
}