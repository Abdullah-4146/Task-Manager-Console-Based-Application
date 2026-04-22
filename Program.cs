using Spectre.Console;
using Task_Manager.Interfaces;
using Task_Manager.Models;
using Task_Manager.Services;
using Task_Manager.Utilities;

namespace Task_Manager
{
    internal class Program
    {
        private static readonly ITaskService _taskService = new TaskService();
        private static bool _showDashboard = true;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            AnsiConsole.Clear();
            ShowWelcomeScreen();
            _taskService.SeedSampleTasks();
            RunApplication();
            ShowGoodbyeScreen();
        }

        private static void ShowWelcomeScreen()
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold cyan]═══════════════════════════════════════[/]");
            AnsiConsole.MarkupLine("[bold cyan]    Welcome to Task Manager[/]");
            AnsiConsole.MarkupLine("[bold cyan]═══════════════════════════════════════[/]");
            AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
            Console.ReadKey(intercept: true);
        }

        private static void ShowGoodbyeScreen()
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold cyan]═══════════════════════════════════════[/]");
            AnsiConsole.MarkupLine("[bold cyan]Thank you for using Task Manager![/]");
            AnsiConsole.MarkupLine("[bold cyan]═══════════════════════════════════════[/]");
        }

        private static void RunApplication()
        {
            bool exit = false;

            while (!exit)
            {
                try
                {
                    AnsiConsole.Clear();

                    if (_showDashboard)
                    {
                        ShowDashboard();
                    }

                    ShowMainMenu();

                    var choice = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                            .Title("[bold cyan]Select an option[/]")
                            .AddChoices(
                                "➕ Create Task",
                                "📋 View All Tasks",
                                "🔍 View Task Details",
                                "✏️  Update Task",
                                "🗑️  Delete Task",
                                "✅ Update Status",
                                "📊 Toggle Dashboard",
                                "🚪 Exit"
                            )
                    );

                    AnsiConsole.WriteLine();

                    switch (choice)
                    {
                        case "➕ Create Task":
                            CreateTask();
                            break;
                        case "📋 View All Tasks":
                            ViewAllTasks();
                            break;
                        case "🔍 View Task Details":
                            ViewTaskById();
                            break;
                        case "✏️  Update Task":
                            UpdateTask();
                            break;
                        case "🗑️  Delete Task":
                            DeleteTask();
                            break;
                        case "✅ Update Status":
                            UpdateTaskStatus();
                            break;
                        case "📊 Toggle Dashboard":
                            _showDashboard = !_showDashboard;
                            continue;
                        case "🚪 Exit":
                            exit = true;
                            break;
                    }

                    if (!exit)
                    {
                        PressAnyKeyToContinue();
                    }
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
                    PressAnyKeyToContinue();
                }
            }
        }

        private static void ShowDashboard()
        {
            var tasks = _taskService.GetAllTasks();
            var total = tasks.Count;
            var completed = tasks.Count(t => t.Status == TodoStatus.Completed);
            var inProgress = tasks.Count(t => t.Status == TodoStatus.InProgress);
            var pending = tasks.Count(t => t.Status == TodoStatus.Pending);
            var overdue = tasks.Count(t => t.DueDate.HasValue && t.DueDate < DateTime.Today && t.Status != TodoStatus.Completed);

            AnsiConsole.MarkupLine("[bold cyan]╔═══════════════════════════════════════════════════════════╗[/]");
            AnsiConsole.MarkupLine("[bold cyan]║                  📊 DASHBOARD[/]                           [bold cyan]║[/]");
            AnsiConsole.MarkupLine("[bold cyan]╚═══════════════════════════════════════════════════════════╝[/]");
            AnsiConsole.MarkupLine($"[cyan]Total Tasks:[/] [bold]{total}[/]");
            AnsiConsole.MarkupLine($"[green]✅ Completed:[/] [bold]{completed}[/]");
            AnsiConsole.MarkupLine($"[yellow]⏳ In Progress:[/] [bold]{inProgress}[/]");
            AnsiConsole.MarkupLine($"[red]⏱️  Pending:[/] [bold]{pending}[/]");
            AnsiConsole.MarkupLine($"[red]⚠️  Overdue:[/] [bold]{overdue}[/]");
            AnsiConsole.WriteLine();

            if (overdue > 0)
                AnsiConsole.MarkupLine($"[red]⚠️  WARNING: You have {overdue} overdue task(s)![/]");
            if (completed == total && total > 0)
                AnsiConsole.MarkupLine("[green]🎉 Congratulations! All tasks completed![/]");

            AnsiConsole.WriteLine();
        }

        private static void ShowMainMenu()
        {
            AnsiConsole.MarkupLine("[bold cyan]╔════════════════════════════════════════════════╗[/]");
            AnsiConsole.MarkupLine("[bold cyan]║           📋 MAIN MENU[/]                       [bold cyan]║[/]");
            AnsiConsole.MarkupLine("[bold cyan]╚════════════════════════════════════════════════╝[/]");
        }

        private static void CreateTask()
        {
            AnsiConsole.MarkupLine("[bold cyan]━━━━━━━ ➕ CREATE NEW TASK ━━━━━━━[/]");
            AnsiConsole.WriteLine();

            string title = InputHelper.ReadRequiredString("  Title");
            string description = InputHelper.ReadOptionalString("  Description (optional)");
            DateTime? dueDate = InputHelper.ReadOptionalDate("  Due date (yyyy-MM-dd, optional)");
            TodoPriority priority = InputHelper.ReadEnum<TodoPriority>("  Priority");

            var task = new TodoTask
            {
                Title = title,
                Description = description,
                DueDate = dueDate,
                Priority = priority,
                Status = TodoStatus.Pending
            };

            var createdTask = _taskService.CreateTask(task);

            AnsiConsole.WriteLine();
            ConsolePrinter.PrintSuccess("✅ Task created successfully!");
            AnsiConsole.WriteLine();
            ConsolePrinter.PrintTask(createdTask);
        }

        private static void ViewAllTasks()
        {
            AnsiConsole.MarkupLine("[bold cyan]━━━━━━━ 📋 ALL TASKS ━━━━━━━[/]");
            AnsiConsole.WriteLine();

            var tasks = _taskService.GetAllTasks();
            ConsolePrinter.PrintTaskList(tasks);
        }

        private static void ViewTaskById()
        {
            AnsiConsole.MarkupLine("[bold cyan]━━━━━━━ 🔍 VIEW TASK ━━━━━━━[/]");
            AnsiConsole.WriteLine();

            int id = InputHelper.ReadInt("  Task ID", 1);
            var task = _taskService.GetTaskById(id);

            AnsiConsole.WriteLine();
            if (task == null)
            {
                ConsolePrinter.PrintError("❌ Task not found");
                return;
            }

            ConsolePrinter.PrintTask(task);
        }

        private static void UpdateTask()
        {
            AnsiConsole.MarkupLine("[bold cyan]━━━━━━━ ✏️  UPDATE TASK ━━━━━━━[/]");
            AnsiConsole.WriteLine();

            int id = InputHelper.ReadInt("  Task ID", 1);
            var existingTask = _taskService.GetTaskById(id);

            if (existingTask == null)
            {
                ConsolePrinter.PrintError("❌ Task not found");
                return;
            }

            AnsiConsole.WriteLine();
            ConsolePrinter.PrintTask(existingTask);
            AnsiConsole.MarkupLine("\n[cyan]Enter updated details:[/]\n");

            string title = InputHelper.ReadRequiredString("  New title");
            string description = InputHelper.ReadOptionalString("  New description (optional)");
            DateTime? dueDate = InputHelper.ReadOptionalDate("  New due date (yyyy-MM-dd, optional)");
            TodoPriority priority = InputHelper.ReadEnum<TodoPriority>("  New priority");
            TodoStatus status = InputHelper.ReadEnum<TodoStatus>("  New status");

            var updatedTask = new TodoTask
            {
                Title = title,
                Description = description,
                DueDate = dueDate,
                Priority = priority,
                Status = status
            };

            bool updated = _taskService.UpdateTask(id, updatedTask);

            AnsiConsole.WriteLine();
            if (updated)
                ConsolePrinter.PrintSuccess("✅ Task updated successfully!");
            else
                ConsolePrinter.PrintError("❌ Task update failed");
        }

        private static void DeleteTask()
        {
            AnsiConsole.MarkupLine("[bold cyan]━━━━━━━ 🗑️  DELETE TASK ━━━━━━━[/]");
            AnsiConsole.WriteLine();

            int id = InputHelper.ReadInt("  Task ID", 1);
            var existingTask = _taskService.GetTaskById(id);

            if (existingTask == null)
            {
                ConsolePrinter.PrintError("❌ Task not found");
                return;
            }

            AnsiConsole.WriteLine();
            ConsolePrinter.PrintTask(existingTask);
            AnsiConsole.WriteLine();

            bool confirm = InputHelper.ReadYesNo("  Delete this task?");
            if (!confirm)
            {
                ConsolePrinter.PrintInfo("⏹️  Operation cancelled");
                return;
            }

            bool deleted = _taskService.DeleteTask(id);

            AnsiConsole.WriteLine();
            if (deleted)
                ConsolePrinter.PrintSuccess("✅ Task deleted successfully!");
            else
                ConsolePrinter.PrintError("❌ Task deletion failed");
        }

        private static void UpdateTaskStatus()
        {
            AnsiConsole.MarkupLine("[bold cyan]━━━━━━━ ✅ UPDATE TASK STATUS ━━━━━━━[/]");
            AnsiConsole.WriteLine();

            int id = InputHelper.ReadInt("  Task ID", 1);
            var existingTask = _taskService.GetTaskById(id);

            if (existingTask == null)
            {
                ConsolePrinter.PrintError("❌ Task not found");
                return;
            }

            AnsiConsole.WriteLine();
            ConsolePrinter.PrintTask(existingTask);
            AnsiConsole.WriteLine();

            TodoStatus newStatus = InputHelper.ReadEnum<TodoStatus>("  New Status");

            bool success = _taskService.UpdateTaskStatus(id, newStatus);

            AnsiConsole.WriteLine();
            if (success)
                ConsolePrinter.PrintSuccess("✅ Task status updated successfully!");
            else
                ConsolePrinter.PrintError("❌ Update failed");
        }

        private static void PressAnyKeyToContinue()
        {
            AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
            Console.ReadKey(intercept: true);
        }
    }
}
