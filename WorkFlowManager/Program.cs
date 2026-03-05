using Microsoft.Extensions.Configuration;
using WorkFlowManager.Data;
using WorkFlowManager.Models;

namespace WorkFlowManager
{
    class Program
    {
        private static TaskRepo _repository;

        static void Main(string[] args)
        {
            try
            {
                // Load configuration
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                string connectionString = configuration.GetConnectionString("DefaultConnection");
                _repository = new TaskRepo(connectionString);

                Console.WriteLine("╔════════════════════════════════════════╗");
                Console.WriteLine("║      WorkFlow Manager Console          ║");
                Console.WriteLine("╚════════════════════════════════════════╝");
                Console.WriteLine();

                bool running = true;
                while (running)
                {
                    running = ShowMainMenu();
                }

                Console.WriteLine("\nThank you for using WorkFlow Manager. Goodbye!");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[FATAL ERROR] {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }

        static bool ShowMainMenu()
        {
            Console.WriteLine("\n─────────────────────────────────────────");
            Console.WriteLine("MAIN MENU");
            Console.WriteLine("─────────────────────────────────────────");
            Console.WriteLine("1. View All Tasks");
            Console.WriteLine("2. View Pending Tasks");
            Console.WriteLine("3. View Overdue Tasks");
            Console.WriteLine("4. Add New Task");
            Console.WriteLine("5. Complete Task");
            Console.WriteLine("6. Update Task");
            Console.WriteLine("7. Delete Task");
            Console.WriteLine("8. View Categories");
            Console.WriteLine("9. View Tasks by Category (Stored Procedure)");
            Console.WriteLine("0. Exit");
            Console.WriteLine("─────────────────────────────────────────");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        ViewAllTasks();
                        break;
                    case "2":
                        ViewPendingTasks();
                        break;
                    case "3":
                        ViewOverdueTasks();
                        break;
                    case "4":
                        AddNewTask();
                        break;
                    case "5":
                        CompleteTask();
                        break;
                    case "6":
                        UpdateTask();
                        break;
                    case "7":
                        DeleteTask();
                        break;
                    case "8":
                        ViewCategories();
                        break;
                    case "9":
                        ViewTasksByCategory();
                        break;
                    case "0":
                        return false;
                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n[WARNING] Invalid option. Please try again.");
                        Console.ResetColor();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR] {ex.Message}");
                Console.ResetColor();
            }

            return true;
        }

        static void ViewAllTasks()
        {
            var tasks = _repository.GetAllTasks();
            DisplayTasks(tasks, "All Tasks");
        }

        static void ViewPendingTasks()
        {
            var tasks = _repository.GetPendingTasks();
            DisplayTasks(tasks, "Pending Tasks");
        }

        static void ViewOverdueTasks()
        {
            var tasks = _repository.GetOverdueTasks();
            DisplayTasks(tasks, "Overdue Tasks");
        }

        static void DisplayTasks(List<Models.Task> tasks, string title)
        {
            Console.WriteLine($"\n{'═',40}");
            Console.WriteLine($"{title.ToUpper()}");
            Console.WriteLine($"{'═',40}");

            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            foreach (var task in tasks)
            {
                Console.ForegroundColor = task.IsCompleted ? ConsoleColor.Green : ConsoleColor.Cyan;
                Console.WriteLine($"\nID: {task.TaskId}");
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine($"Description: {task.Description ?? "N/A"}");
                Console.WriteLine($"Category ID: {task.CategoryId}");
                Console.WriteLine($"Due Date: {task.DueDate:yyyy-MM-dd}");
                Console.WriteLine($"Status: {(task.IsCompleted ? "Completed" : "Pending")}");
                if (task.IsCompleted && task.CompletedDate.HasValue)
                    Console.WriteLine($"Completed: {task.CompletedDate.Value:yyyy-MM-dd HH:mm}");
                Console.ResetColor();
                Console.WriteLine(new string('-', 40));
            }

            Console.WriteLine($"\nTotal: {tasks.Count} task(s)");
        }

        static void AddNewTask()
        {
            Console.WriteLine("\n--- Add New Task ---");

            Console.Write("Title: ");
            string title = Console.ReadLine();

            Console.Write("Description (optional): ");
            string description = Console.ReadLine();

            ViewCategories();
            Console.Write("Category ID: ");
            if (!int.TryParse(Console.ReadLine(), out int categoryId))
            {
                throw new ArgumentException("Invalid category ID");
            }

            Console.Write("Due Date (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dueDate))
            {
                throw new ArgumentException("Invalid date format");
            }

            var task = new Models.Task
            {
                Title = title,
                Description = string.IsNullOrWhiteSpace(description) ? null : description,
                CategoryId = categoryId,
                DueDate = dueDate,
                IsCompleted = false,
                CreatedDate = DateTime.Now
            };

            _repository.AddTask(task);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[SUCCESS] Task added successfully!");
            Console.ResetColor();
        }

        static void CompleteTask()
        {
            Console.Write("\nEnter Task ID to complete: ");
            if (!int.TryParse(Console.ReadLine(), out int taskId))
            {
                throw new ArgumentException("Invalid task ID");
            }

            _repository.CompleteTask(taskId);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[SUCCESS] Task marked as completed!");
            Console.ResetColor();
        }

        static void UpdateTask()
        {
            Console.Write("\nEnter Task ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int taskId))
            {
                throw new ArgumentException("Invalid task ID");
            }

            var tasks = _repository.GetAllTasks();
            var existingTask = tasks.FirstOrDefault(t => t.TaskId == taskId);

            if (existingTask == null)
            {
                throw new Exception($"Task with ID {taskId} not found");
            }

            Console.WriteLine($"\nCurrent Title: {existingTask.Title}");
            Console.Write("New Title (press Enter to keep current): ");
            string title = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(title))
                existingTask.Title = title;

            Console.WriteLine($"Current Description: {existingTask.Description ?? "N/A"}");
            Console.Write("New Description (press Enter to keep current): ");
            string description = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(description))
                existingTask.Description = description;

            Console.WriteLine($"Current Due Date: {existingTask.DueDate:yyyy-MM-dd}");
            Console.Write("New Due Date (yyyy-MM-dd, press Enter to keep current): ");
            string dueDateStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(dueDateStr) && DateTime.TryParse(dueDateStr, out DateTime dueDate))
                existingTask.DueDate = dueDate;

            _repository.UpdateTask(existingTask);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[SUCCESS] Task updated successfully!");
            Console.ResetColor();
        }

        static void DeleteTask()
        {
            Console.Write("\nEnter Task ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int taskId))
            {
                throw new ArgumentException("Invalid task ID");
            }

            Console.Write($"Are you sure you want to delete task {taskId}? (y/n): ");
            string confirmation = Console.ReadLine();

            if (confirmation?.ToLower() == "y")
            {
                _repository.DeleteTask(taskId);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n[SUCCESS] Task deleted successfully!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("\nDeletion cancelled.");
            }
        }

        static void ViewCategories()
        {
            var categories = _repository.GetAllCategories();
            Console.WriteLine("\n--- Available Categories ---");
            foreach (var category in categories)
            {
                Console.WriteLine($"ID: {category.CategoryId} - {category.Name} ({category.Description})");
            }
        }

        static void ViewTasksByCategory()
        {
            ViewCategories();
            Console.Write("\nEnter Category ID: ");
            if (!int.TryParse(Console.ReadLine(), out int categoryId))
            {
                throw new ArgumentException("Invalid category ID");
            }

            var tasks = _repository.GetTasksUsingStoredProcedure(categoryId);
            DisplayTasks(tasks, $"Tasks in Category {categoryId}");
        }
    }
}