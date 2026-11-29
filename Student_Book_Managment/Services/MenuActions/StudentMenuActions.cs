using Student_Book_Managment.Enums;
using Student_Book_Managment.Helpers.Printers;
using Student_Book_Managment.Helpers.Printers.TableStyles;
using Student_Book_Managment.Helpers.Prompters;
using Student_Book_Managment.Helpers.UI.Printers;
using Student_Book_Managment.Services.Managers;
using Student_Managment.Models;

namespace Student_Book_Managment.Services.MenuActions
{
    static class StudentMenuActions
    {
        private static string optionsConverter(AUTH option) => option switch
        {
            AUTH.Login => "Login",
            AUTH.Register => "Register",
            _ => option.ToString()
        };

        private static AUTH[] choices = [AUTH.Login, AUTH.Register];
        public static void Auth()
        {
            while (Session.CurrentStudent is null)
            {
                AUTH choice = PromptPrinter.SelectionPrinter(title: "What would you like to do?", choices: choices, converter: optionsConverter);

                if (choice == AUTH.Login)
                {
                    Login();
                }
                else
                {
                    Register();
                }
            }
        }

        public static void Login()
        {
            if (StudentPrompter.PromptName(txt: "Input your name: ") is not string name) return;
            if (StudentPrompter.PromptPassword(txt: "Input your password: ", validator: p => !string.IsNullOrEmpty(p)) is not string password) return;
            if (StudentPrompter.PromptEmail(txt: "Input your email: ") is not string email) return;

            if (StudentManager.Login(name, password, email))
            {
                MarkupPrinter.PrintSuccess($"Successfully logged in as: {name}.");
            }
            else
            {
                MarkupPrinter.PrintError("Invalid credentials.");
            }
        }

        public static void Register()
        {
            Student? student = StudentPrompter.PromptStudent();

            if (student is null)
            {
                return;
            }

            bool success = StudentManager.AddStudent(student);

            if (success)
            {
                Session.CurrentStudent = student;
            }
            else
            {
                MarkupPrinter.PrintError("Email is already taken.");
            }
        }

        public static void AddStudentAction()
        {
            if (StudentPrompter.PromptStudent() is not Student studentToAdd) return;

            bool success = StudentManager.AddStudent(studentToAdd);

            if (success)
            {
                MarkupPrinter.PrintSuccess("\nStudent added successfully!");
                TablePrinter.PrintObj(studentToAdd, MethodStyles.AddStyles);
            }
            else
            {
                MarkupPrinter.PrintError($"\nadding the Student failed. email: {studentToAdd.Email} is already taken!");
            }
        }

        public static void ModifyGrade()
        {
            if (StudentManager.IsEmpty())
            {
                MarkupPrinter.PrintError("\nThere are no students!");
                return;
            }

            int id = StudentPrompter.PromptId();

            StudentManager.FindStudentById(id, out Student? foundStudent);

            if (foundStudent == null)
            {
                MarkupPrinter.PrintError($"\nStudent with id: {id} couldn't be found!");
            }
            else
            {
                if (StudentPrompter.PromptGrade() is not char grade) return;
                char pastGrade = foundStudent.Grade;

                if (StudentManager.ModifyGrade(foundStudent!, grade))
                {
                    MarkupPrinter.PrintSuccess($"\n{foundStudent.Name}'s grade modified successfully! ({pastGrade} -> {grade}).");
                }
                else
                {
                    MarkupPrinter.PrintError($"\n{foundStudent.Name}'s grade is already {grade}.");
                }
            }
        }

        public static void RemoveStudentByIdAction()
        {
            if (StudentManager.IsEmpty())
            {
                MarkupPrinter.PrintError("\nThere are no Students!");
            }

            int id = StudentPrompter.PromptId();

            bool foundSuccessfully = StudentManager.FindStudentById(id, out Student? student);

            if (foundSuccessfully)
            {
                StudentManager.RemoveStudent(student!);
                MarkupPrinter.PrintSuccess("\nStudent removed successfully!");
                TablePrinter.PrintObj(student!, MethodStyles.RemoveStyles);
            }
            else
            {
                MarkupPrinter.PrintError($"\nStudent with id: {id} couldn't be found.");
            }
        }

        public static void FindStudentsByRollNum()
        {
            if (StudentPrompter.PromptRollNum() is not int rollNum) return;

            if (StudentManager.IsEmpty())
            {
                MarkupPrinter.PrintError("\nThere are no Students!");
                return;
            }

            bool success = StudentManager.FindStudentsByRollNum(rollNum, out List<Student>? students);

            if (success)
            {
                {
                    MarkupPrinter.PrintColoredHeader($"ROLL [{rollNum}]", MethodStyles.FindStyles);

                    foreach (Student student in students!)
                    {
                        TablePrinter.PrintObj(student, MethodStyles.FindStyles);
                    }
                }

            }
            else
            {
                MarkupPrinter.PrintError($"\nStudents in roll number: {rollNum} couldn't be found.");
            }
        }
        public static void FindStudentByIdAction()
        {
            if(StudentManager.IsEmpty())
            {
                MarkupPrinter.PrintError("\nThere are no Students!");
                return;
            }

            int id = StudentPrompter.PromptId();

            bool foundSuccessfully = StudentManager.FindStudentById(id, out Student? student);

            if (foundSuccessfully)
            {
                MarkupPrinter.PrintSuccess("\nStudent found successfully!");
                TablePrinter.PrintObj(student!, MethodStyles.FindStyles);
            }
            else
            {
                MarkupPrinter.PrintError($"\nStudent with id: {id} couldn't be found.");
            }
        }

        public static void RemoveAllStudents()
        {

            if (StudentManager.IsEmpty())
            {
                MarkupPrinter.PrintError("\nThere are no Students!");
                return;
            }

            bool sure = PromptPrinter.SelectionPromptConfirm();

            if (sure)
            {
                StudentManager.RemoveAllStudents();
                MarkupPrinter.PrintSuccess("\nStudents removed successfully!");
            }
        }

    }
}
