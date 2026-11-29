using Student_Book_Managment.Enums;
using Student_Book_Managment.Services.Managers;
using Student_Book_Managment.Services.MenuActions;
using Student_Book_Managment.Services.StudentsService;

namespace Student_Book_Managment.Services.MENUACTIONs
{
    public static class MenuCatalog
    {
        public static MENUACTION[] StudentActions = // array holding Actions that student role can run.
        {
            // Library
            MENUACTION.BorrowBook,
            MENUACTION.ReturnBook,

            // Display
            MENUACTION.DisplayBorrowedBooks,
            MENUACTION.DisplayAllBooks,
            MENUACTION.DisplayBooksByYear,

            // Find
            MENUACTION.FindBookById,
            MENUACTION.FindBookByTitle,

            // Back
            MENUACTION.Back,

            // Exit
            MENUACTION.Exit
        };

        public static MENUACTION[] AdminActions = // array holding Actions that admin role can run.
         {
            // Add
            MENUACTION.AddStudent,
            MENUACTION.AddBook,

            // Update
            MENUACTION.UpdateStudentGrade,

            // Display
            MENUACTION.DisplayAllStudents,
            MENUACTION.DisplayStudentsByGrade,
            MENUACTION.DisplayAllBooks,
            MENUACTION.DisplayBooksByYear,

            // Find
            MENUACTION.FindBookById,
            MENUACTION.FindBookByTitle,
            MENUACTION.FindStudentById,
            MENUACTION.FindStudentsByRollNumber,

            // Remove
            MENUACTION.RemoveStudentById,
            MENUACTION.RemoveBookById,
            MENUACTION.RemoveAllStudents,
            MENUACTION.RemoveAllBooks,

            //Back
            MENUACTION.Back,

            // Exit
            MENUACTION.Exit
        };

        public static string ToDisplayText(MENUACTION action) => action switch // using switch case to match Menu Action enum options to the markup text thats supposed to be displayed
                                                                               // in selectionPrompt (Ansi Console).
        {
            // Add
            MENUACTION.AddStudent => "[green]Add a student[/]",
            MENUACTION.AddBook => "[green]Add a book[/]",

            // Library
            MENUACTION.BorrowBook => "[green]Borrow a book[/]",
            MENUACTION.ReturnBook => "[green]Return a book[/]",

            // Update
            MENUACTION.UpdateStudentGrade => "[yellow]Update student's grade[/]",

            // Display
            MENUACTION.DisplayBorrowedBooks => "[cyan]Display borrowed books[/]",
            MENUACTION.DisplayAllStudents => "[cyan]Display all students[/]",
            MENUACTION.DisplayStudentsByGrade => "[cyan]Display students by grade[/]",
            MENUACTION.DisplayAllBooks => "[cyan]Display all books[/]",
            MENUACTION.DisplayBooksByYear => "[cyan]Display books by year[/]",

            // Find
            MENUACTION.FindBookById => "[magenta]Find book by id[/]",
            MENUACTION.FindBookByTitle => "[magenta]Find book by title[/]",
            MENUACTION.FindStudentById => "[magenta]Find student by id[/]",
            MENUACTION.FindStudentsByRollNumber => "[magenta]Find students by roll number[/]",

            // Remove
            MENUACTION.RemoveStudentById => "[red]Remove student by id[/]",
            MENUACTION.RemoveBookById => "[red]Remove book by id[/]",
            MENUACTION.RemoveAllStudents => "[red]Remove all students[/]",
            MENUACTION.RemoveAllBooks => "[red]Remove all books[/]",

            //Back
            MENUACTION.Back => "[silver]Back[/]",

            // Exit
            MENUACTION.Exit => "[grey]Exit[/]",

            _ => action.ToString()
        };

        public static Dictionary<MENUACTION, Action> Actions = new() // storing all action enum items as key, and actual Action (method reference) as the value.
        {
            // Library
            [MENUACTION.BorrowBook] = BookMenuActions.BorrowBook,
            [MENUACTION.ReturnBook] = BookMenuActions.ReturnBook,
            [MENUACTION.DisplayBorrowedBooks] = BookMenuActions.DisplayBorrowedBooks,

            // Add
            [MENUACTION.AddStudent] = StudentMenuActions.AddStudentAction,
            [MENUACTION.AddBook] = BookMenuActions.AddBook,

            // Update
            [MENUACTION.UpdateStudentGrade] = StudentMenuActions.ModifyGrade,

            // Display
            [MENUACTION.DisplayAllStudents] = StudentManager.DisplayAllStudents,
            [MENUACTION.DisplayStudentsByGrade] = StudentManager.DisplayStudentsByGrade,
            [MENUACTION.DisplayAllBooks] = BookManager.DisplayAllBooks,
            [MENUACTION.DisplayBooksByYear] = BookManager.DisplayBooksByYear,

            // Find
            [MENUACTION.FindStudentById] = StudentMenuActions.FindStudentByIdAction,
            [MENUACTION.FindStudentsByRollNumber] = StudentMenuActions.FindStudentsByRollNum,
            [MENUACTION.FindBookById] = BookMenuActions.FindBookById,
            [MENUACTION.FindBookByTitle] = BookMenuActions.FindBookByTitle,

            // Remove
            [MENUACTION.RemoveStudentById] = StudentMenuActions.RemoveStudentByIdAction,
            [MENUACTION.RemoveAllStudents] = StudentMenuActions.RemoveAllStudents,
            [MENUACTION.RemoveBookById] = BookMenuActions.RemoveBookById,
            [MENUACTION.RemoveAllBooks] = BookMenuActions.RemoveAllBooks
        };

    }
}
