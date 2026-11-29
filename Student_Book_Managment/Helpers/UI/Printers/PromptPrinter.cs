using Spectre.Console;

namespace Student_Book_Managment.Helpers.UI.Printers
{
    public static class PromptPrinter
    {
        public static T SelectionPrinter<T>(IEnumerable<T> choices, Func<T, string>? converter = null, int? pageSize = 10, string? title = null) where T : notnull
        {
            int pgSz = pageSize ?? 10;
            string ttl = title ?? string.Empty;

            SelectionPrompt<T> prompt = new SelectionPrompt<T>()
            .Title(ttl)
            .AddChoices(choices)
            .PageSize(pgSz);

            if (converter != null)
            {
                prompt.UseConverter(converter);
            }

            return AnsiConsole.Prompt(prompt);
        }

        public static bool SelectionPromptConfirm(string title = "Confirm your action")
        {
            string converter(bool boolean) => boolean switch
            {
                true => "[green]Yes[/]",
                false => "[red]No[/]"
            };

            SelectionPrompt<bool> prompt = new SelectionPrompt<bool>()
                .Title(title)
                .AddChoices([true, false])
                .UseConverter(converter);

            return AnsiConsole.Prompt(prompt);
        }
    }
}
