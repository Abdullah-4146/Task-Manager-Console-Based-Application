using Spectre.Console;
using Task_Manager.Models;

namespace Task_Manager.Utilities
{
    public static class ConsolePrinter
    {
        public static void PrintTask(TodoTask task)
        {
            var table = new Table()
            {
                Title = new TableTitle($"[bold cyan]Task #{task.Id}[/]"),
                Border = TableBorder.Rounded,
                BorderStyle = Style.Parse("cyan")
            };

            table.AddColumn(new TableColumn("[cyan]Property[/]").Width(15));
            table.AddColumn(new TableColumn("[white]Value[/]").LeftAligned());

            table.AddRow("[yellow]ID[/]", $"[bold]{task.Id}[/]");
            table.AddRow("[yellow]Title[/]", $"[bold white]{task.Title}[/]");
            table.AddRow("[yellow]Description[/]", task.Description.Length > 0 ? task.Description : "[dim]N/A[/]");
            table.AddRow("[yellow]Due Date[/]", task.DueDate?.ToString("yyyy-MM-dd") ?? "[dim]N/A[/]");
            table.AddRow("[yellow]Priority[/]", GetPriorityBadge(task.Priority));
            table.AddRow("[yellow]Status[/]", GetStatusBadge(task.Status));
            table.AddRow("[yellow]Created[/]", $"[dim]{task.CreatedAt:yyyy-MM-dd HH:mm}[/]");
            table.AddRow("[yellow]Updated[/]", task.UpdatedAt?.ToString("yyyy-MM-dd HH:mm") ?? "[dim]Never[/]");

            AnsiConsole.Write(table);
        }

        public static void PrintTaskList(List<TodoTask> tasks)
        {
            if (tasks == null || tasks.Count == 0)
            {
                var panel = new Panel("[bold yellow]No tasks found[/]")
                {
                    Border = BoxBorder.Rounded,
                    BorderStyle = Style.Parse("yellow"),
                    Padding = new Padding(2, 1)
                };
                AnsiConsole.Write(panel);
                return;
            }

            var table = new Table()
            {
                Title = new TableTitle($"[bold cyan]📋 Tasks ({tasks.Count})[/]"),
                Border = TableBorder.Rounded,
                BorderStyle = Style.Parse("cyan")
            };

            table.AddColumn(new TableColumn("[cyan bold]ID[/]").Width(5).Centered());
            table.AddColumn(new TableColumn("[cyan bold]Title[/]").LeftAligned());
            table.AddColumn(new TableColumn("[cyan bold]Description[/]").Width(20).LeftAligned());
            table.AddColumn(new TableColumn("[cyan bold]Priority[/]").Width(12).Centered());
            table.AddColumn(new TableColumn("[cyan bold]Status[/]").Width(12).Centered());
            table.AddColumn(new TableColumn("[cyan bold]Due Date[/]").Width(12).Centered());

            foreach (var task in tasks)
            {
                string dueDate = task.DueDate?.ToString("yyyy-MM-dd") ?? "[dim]─[/]";

                // Color code based on urgency
                string dueColor = "[white]";
                if (task.DueDate.HasValue && task.Status != TodoStatus.Completed)
                {
                    if (task.DueDate < DateTime.Today)
                        dueColor = "[red bold]"; // Overdue
                    else if (task.DueDate <= DateTime.Today.AddDays(1))
                        dueColor = "[yellow bold]"; // Due soon
                    else if (task.DueDate <= DateTime.Today.AddDays(3))
                        dueColor = "[yellow]"; // Coming up
                }

                table.AddRow(
                    $"[bold yellow]{task.Id}[/]",
                    $"[bold]{Truncate(task.Title, 40)}[/]",
                    $"[dim]{Truncate(task.Description, 20)}[/]",
                    GetPriorityBadge(task.Priority),
                    GetStatusBadge(task.Status),
                    $"{dueColor}{dueDate}[/]"
                );
            }

            AnsiConsole.Write(table);

            // Print summary
            var completed = tasks.Count(t => t.Status == TodoStatus.Completed);
            var inProgress = tasks.Count(t => t.Status == TodoStatus.InProgress);
            var pending = tasks.Count(t => t.Status == TodoStatus.Pending);

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine($"[green]✅ Completed: {completed}[/] | [yellow]⏳ In Progress: {inProgress}[/] | [red]⏱️  Pending: {pending}[/]");
        }

        public static void PrintSuccess(string message)
        {
            var panel = new Panel($"[bold green]{message}[/]")
            {
                Border = BoxBorder.Rounded,
                BorderStyle = Style.Parse("green"),
                Padding = new Padding(1, 0)
            };
            AnsiConsole.Write(panel);
        }

        public static void PrintError(string message)
        {
            var panel = new Panel($"[bold red]{message}[/]")
            {
                Border = BoxBorder.Rounded,
                BorderStyle = Style.Parse("red"),
                Padding = new Padding(1, 0)
            };
            AnsiConsole.Write(panel);
        }

        public static void PrintInfo(string message)
        {
            var panel = new Panel($"[bold blue]{message}[/]")
            {
                Border = BoxBorder.Rounded,
                BorderStyle = Style.Parse("blue"),
                Padding = new Padding(1, 0)
            };
            AnsiConsole.Write(panel);
        }

        private static string GetPriorityBadge(TodoPriority priority) => priority switch
        {
            TodoPriority.Low => "[green]🟢 Low[/]",
            TodoPriority.Medium => "[yellow]🟡 Medium[/]",
            TodoPriority.High => "[red]🔴 High[/]",
            _ => "[gray]? Unknown[/]"
        };

        private static string GetStatusBadge(TodoStatus status) => status switch
        {
            TodoStatus.Pending => "[red]⏱️  Pending[/]",
            TodoStatus.InProgress => "[yellow]⏳ In Progress[/]",
            TodoStatus.Completed => "[green]✅ Completed[/]",
            _ => "[gray]? Unknown[/]"
        };

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "[dim]─[/]";

            return value.Length <= maxLength
                ? value
                : value[..(maxLength - 3)] + "...";
        }
    }
}
