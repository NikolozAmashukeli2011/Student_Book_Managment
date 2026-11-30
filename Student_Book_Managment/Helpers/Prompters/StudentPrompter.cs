using Student_Managment.Models;
using System.Net.Mail;

namespace Student_Book_Managment.Helpers.Prompters
{
    internal class StudentPrompter
    {
        private static bool IsValidPassword(string? password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return false;

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSymbol = password.Any(ch => !char.IsLetterOrDigit(ch));

            return hasUpper && hasLower && hasDigit && hasSymbol;
        }

        public static string? PromptPassword(string txt = "Input student's password (type Back to return): ", string errTxt = "Input must be a text, try again: ", Func<string, bool>? validator = null)
        {
            if (validator is null) errTxt = "Password must be 8 chars long, must contain 1 upper and lower case letter & 1 symbol. try again: ";

            validator ??= IsValidPassword;
            return Prompter.TryPromptValid(txt, errTxt, p => validator(p), out string password, canExit: true) ? password : null;
        }

        public static DateOnly? PromptBirthDate(string txt = "Input student's Birth date (yyyy-MM-dd) (type Back to return): ", string errTxt = "Input must be in a valid format (yyyy-MM-dd), and year that's greater than 6, and below 100, try again: ", string retryTxt = "Age must be below 100 and above 6, try again: ")
        {
            return Prompter.TryPromptValid(txt, errTxt, a => Student.CalculateAge(a) is >= 6 and <= 100, out DateOnly birthDate, canExit: true) ? birthDate : null;
        }

        public static int PromptId(string txt = "Input student's Id (type Back to return): ", string errTxt = "Input must be an integer, try again: ") => Prompter.PromptGeneric<int>(txt, errTxt);

        public static string? PromptName(string txt = "Input student's name (type Back to return): ", string errTxt = "input must be a text, try again: ",
        string retryTxt = "Input mustn't be an empty text, and shouldn't contain a number, try again: ")
        {
            return Prompter.TryPromptValid(txt, errTxt, n => !string.IsNullOrEmpty(n) && !n.Any(char.IsDigit), out string name, canExit: true) ? name.Trim() : null;
        }

        public static int? PromptRollNum(string txt = "Input student's roll number (type Back to return): ", string errTxt = "input must be an integer, try again: ")
        {
            if (Prompter.TryPromptGeneric(txt, errTxt, out int num, canExit: true)) return num; return null;
        }

        public static char? PromptGrade(string txt = "Input student's grade (type Back to return): ", string errTxt = "Grade must be a letter (A-F, Excluding E), try again: ")
        {
            return Prompter.TryPromptValid(txt, errTxt, g => Student.IsValidGrade(char.ToUpper(g)), out char grade, canExit: true) ? char.ToUpper(grade) : null;
        }

        public static string? PromptEmail(string txt = "Input student's email (type Back to return): ", string errTxt = "Input must be an valid Email, try again: ")
        {
            return Prompter.TryPromptValid(txt, errTxt, e => MailAddress.TryCreate(e, out MailAddress? parsed) && parsed.Address == e, out string email, canExit: true) ? email : null;
        }

        public static Student? PromptStudent()
        {
            if (PromptPassword() is not string password) return null;
            if (PromptBirthDate() is not DateOnly birthDate) return null;
            if (PromptName() is not string name) return null;
            if (PromptRollNum() is not int rollNum) return null;
            if (PromptGrade() is not char grade) return null;
            if (PromptEmail() is not string email) return null;

            Student student = Student.Register(password, birthDate, name, rollNum, grade, email);

            return student;
        }
    }
}
