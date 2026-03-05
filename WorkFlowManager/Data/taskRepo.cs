using System.Data;
using System.Data.SqlClient;
using WorkFlowManager.Models;

namespace WorkFlowManager.Data
{
    public class TaskRepo
    {
        private readonly string _connectionString;

        public TaskRepo(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be null or empty", nameof(connectionString));

            _connectionString = connectionString;
        }

        public List<Models.Task> GetAllTasks()
        {
            var tasks = new List<Models.Task>();

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("SELECT TaskId, Title, Description, CategoryId, DueDate, IsCompleted, CreatedDate, CompletedDate FROM Tasks", connection);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tasks.Add(new Models.Task
                            {
                                TaskId = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                                CategoryId = reader.GetInt32(3),
                                DueDate = reader.GetDateTime(4),
                                IsCompleted = reader.GetBoolean(5),
                                CreatedDate = reader.GetDateTime(6),
                                CompletedDate = reader.IsDBNull(7) ? null : reader.GetDateTime(7)
                            });
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while retrieving tasks: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error while retrieving tasks: {ex.Message}", ex);
            }

            return tasks;
        }

        public List<Models.Task> GetTasksByCategory(int categoryId)
        {
            // Using LINQ to filter tasks by category
            var allTasks = GetAllTasks();
            return allTasks.Where(t => t.CategoryId == categoryId).ToList();
        }

        public List<Models.Task> GetPendingTasks()
        {
            // Using LINQ to get incomplete tasks
            var allTasks = GetAllTasks();
            return allTasks.Where(t => !t.IsCompleted).OrderBy(t => t.DueDate).ToList();
        }

        public List<Models.Task> GetOverdueTasks()
        {
            // Using LINQ to get overdue tasks
            var allTasks = GetAllTasks();
            return allTasks.Where(t => !t.IsCompleted && t.DueDate < DateTime.Now).ToList();
        }

        public void AddTask(Models.Task task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            if (string.IsNullOrWhiteSpace(task.Title))
                throw new ArgumentException("Task title cannot be empty", nameof(task.Title));

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(
                        "INSERT INTO Tasks (Title, Description, CategoryId, DueDate, IsCompleted, CreatedDate) " +
                        "VALUES (@Title, @Description, @CategoryId, @DueDate, @IsCompleted, @CreatedDate)",
                        connection);

                    command.Parameters.AddWithValue("@Title", task.Title);
                    command.Parameters.AddWithValue("@Description", task.Description ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@CategoryId", task.CategoryId);
                    command.Parameters.AddWithValue("@DueDate", task.DueDate);
                    command.Parameters.AddWithValue("@IsCompleted", task.IsCompleted);
                    command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                    command.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while adding task: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error while adding task: {ex.Message}", ex);
            }
        }

        public void UpdateTask(Models.Task task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            if (string.IsNullOrWhiteSpace(task.Title))
                throw new ArgumentException("Task title cannot be empty", nameof(task.Title));

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(
                        "UPDATE Tasks SET Title = @Title, Description = @Description, CategoryId = @CategoryId, " +
                        "DueDate = @DueDate, IsCompleted = @IsCompleted, CompletedDate = @CompletedDate " +
                        "WHERE TaskId = @TaskId",
                        connection);

                    command.Parameters.AddWithValue("@TaskId", task.TaskId);
                    command.Parameters.AddWithValue("@Title", task.Title);
                    command.Parameters.AddWithValue("@Description", task.Description ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@CategoryId", task.CategoryId);
                    command.Parameters.AddWithValue("@DueDate", task.DueDate);
                    command.Parameters.AddWithValue("@IsCompleted", task.IsCompleted);
                    command.Parameters.AddWithValue("@CompletedDate", task.CompletedDate ?? (object)DBNull.Value);

                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected == 0)
                        throw new Exception($"Task with ID {task.TaskId} not found");
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while updating task: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error while updating task: {ex.Message}", ex);
            }
        }

        public void CompleteTask(int taskId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(
                        "UPDATE Tasks SET IsCompleted = 1, CompletedDate = @CompletedDate WHERE TaskId = @TaskId",
                        connection);

                    command.Parameters.AddWithValue("@TaskId", taskId);
                    command.Parameters.AddWithValue("@CompletedDate", DateTime.Now);

                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected == 0)
                        throw new Exception($"Task with ID {taskId} not found");
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while completing task: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error while completing task: {ex.Message}", ex);
            }
        }

        public void DeleteTask(int taskId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("DELETE FROM Tasks WHERE TaskId = @TaskId", connection);
                    command.Parameters.AddWithValue("@TaskId", taskId);

                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected == 0)
                        throw new Exception($"Task with ID {taskId} not found");
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while deleting task: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error while deleting task: {ex.Message}", ex);
            }
        }

        public List<Category> GetAllCategories()
        {
            var categories = new List<Category>();

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("SELECT CategoryId, Name, Description FROM Categories", connection);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new Category
                            {
                                CategoryId = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Description = reader.IsDBNull(2) ? null : reader.GetString(2)
                            });
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while retrieving categories: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error while retrieving categories: {ex.Message}", ex);
            }

            return categories;
        }

        // Using stored procedure
        public List<Models.Task> GetTasksUsingStoredProcedure(int categoryId)
        {
            var tasks = new List<Models.Task>();

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("sp_GetTasksByCategory", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    command.Parameters.AddWithValue("@CategoryId", categoryId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tasks.Add(new Models.Task
                            {
                                TaskId = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                                CategoryId = reader.GetInt32(3),
                                DueDate = reader.GetDateTime(4),
                                IsCompleted = reader.GetBoolean(5),
                                CreatedDate = reader.GetDateTime(6),
                                CompletedDate = reader.IsDBNull(7) ? null : reader.GetDateTime(7)
                            });
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database error while executing stored procedure: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error while executing stored procedure: {ex.Message}", ex);
            }

            return tasks;
        }
    }
}