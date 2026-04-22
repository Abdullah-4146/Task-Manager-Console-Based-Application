using Spectre.Console;

namespace Task_Manager.Utilities
{
    public static class InputHelper
    {
        public static string ReadRequiredString(string prompt)
        {
            while (true)
            {
                var input = AnsiConsole.Ask<string>($"[bold cyan]{prompt}:[/] ");

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                AnsiConsole.MarkupLine("[red]❌ Input cannot be empty. Please try again.[/]");
            }
        }

        public static string ReadOptionalString(string prompt)
        {
            return AnsiConsole.Ask<string>($"[bold cyan]{prompt}:[/] ", "").Trim();
        }

        public static int ReadInt(string prompt, int minValue = int.MinValue, int maxValue = int.MaxValue)
        {
            while (true)
            {
                var input = AnsiConsole.Ask<string>($"[bold cyan]{prompt}:[/] ");

                if (int.TryParse(input, out int number) &&
                    number >= minValue &&
                    number <= maxValue)
                {
                    return number;
                }

                AnsiConsole.MarkupLine($"[red]❌ Enter a valid number between {minValue} and {maxValue}.[/]");
            }
        }

        public static DateTime? ReadOptionalDate(string prompt)
        {
            while (true)
            {
                var input = AnsiConsole.Ask<string>($"[bold cyan]{prompt}:[/] ", "");

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                if (DateTime.TryParse(input, out DateTime date))
                {
                    if (date.Date < DateTime.Today)
                    {
                        if (!AnsiConsole.Confirm("[yellow]⚠️  This date is in the past. Continue?[/]"))
                            continue;
                    }
                    return date.Date;
                }

                AnsiConsole.MarkupLine("[red]❌ Invalid date format. Use yyyy-MM-dd or leave blank.[/]");
            }
        }

        public static T ReadEnum<T>(string title) where T : struct, Enum
        {
            var values = Enum.GetValues<T>();
            var choices = values.Select(v => v.ToString()).ToList();

            AnsiConsole.MarkupLine($"[bold cyan]{title}:[/]");
            var selected = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .AddChoices(choices)
                    .HighlightStyle(Style.Parse("yellow"))
            );

            return (T)Enum.Parse(typeof(T), selected);
        }

        public static bool ReadYesNo(string prompt)
        {
            return AnsiConsole.Confirm($"[bold cyan]{prompt}[/]", defaultValue: false);
        }
    }
}
