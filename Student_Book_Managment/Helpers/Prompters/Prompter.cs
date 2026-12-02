using Student_Book_Managment.Helpers.UI.Printers;
using System.Globalization;

namespace Student_Book_Managment.Helpers.Prompters
{
    static class Prompter // a static helper class, whos sole purpose is to get user input, validate it, and run a loop while until the desired type is inputted, which is then returned.
    {
        private static string ExitWord = "Back";

        private static bool Exit(string? txt) => string.Equals(txt?.Trim(), ExitWord, StringComparison.OrdinalIgnoreCase);

        public static T PromptGeneric<T>(string startingTxt, string errTxt) where T : IParsable<T> // IParsable<T> means this type can be created from a string value.
        {
            TryPromptGeneric(startingTxt, errTxt, out T result);

            return result;
        }

        public static bool TryPromptGeneric<T>(string startingTxt, string errTxt, out T result, bool canExit = false) where T : IParsable<T>
        {

            Console.WriteLine(startingTxt);
            string? input = Console.ReadLine();

            if (canExit && Exit(input!))
            {
                result = default!;
                return false;
            }

            while (!T.TryParse(input, CultureInfo.InvariantCulture, out result!))
            {
                MarkupPrinter.PrintError(errTxt);
                input = Console.ReadLine();


                if (canExit && Exit(input!))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool TryPromptValid<T>(string txt, string errTxt, Func<T, bool> validation, out T result, bool canExit = false) where T : IParsable<T>
        {
            Console.WriteLine(txt);

            while (true)
            {
                string? input = Console.ReadLine();

                if (canExit && Exit(input))
                {
                    result = default!;
                    return false;
                }

                if (T.TryParse(input, CultureInfo.InvariantCulture, out result!) && validation(result))
                {
                    return true;
                }
                else
                {
                    MarkupPrinter.PrintError(errTxt);
                }
            }
        }

        public static string PromptString(string startingTxt, string typeErrTxt, string retryTxt = "Input mustn't be empty, Try again: ")
        {
            string result = PromptGeneric<string>(startingTxt, typeErrTxt);

            while (string.IsNullOrWhiteSpace(result))
            {
                result = PromptGeneric<string>(retryTxt, typeErrTxt);
            }

            return result;
        }

    }
}
