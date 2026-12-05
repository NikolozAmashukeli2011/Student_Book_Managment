using Student_Book_Managment.Enums;
using Student_Book_Managment.Services.Managers;

namespace Student_Book_Managment.Services.MenuActions
{
    public static class MenuCatalog
    {
        public static MENU_ACTION[] StudentActions = // array holding Actions that student role can run.
        {
            // Library
            MENU_ACTION.BorrowBook,
            MENU_ACTION.ReturnBook,

            // Display
            MENU_ACTION.DisplayBorrowedBooks,
            MENU_ACTION.DisplayAllBooks,
            MENU_ACTION.DisplayBooksByYear,

            // Find
            MENU_ACTION.FindBookById,
            MENU_ACTION.FindBookByTitle,

            // Back
            MENU_ACTION.Back,

            // Exit
            MENU_ACTION.Exit
        };

        public static MENU_ACTION[] AdminActions = // array holding Actions that admin role can run.
         {
            // Add
            MENU_ACTION.AddStudent,
            MENU_ACTION.AddBook,
            MENU_ACTION.IncreaseBookStock,

            // Update
            MENU_ACTION.UpdateStudentGrade,

            // Display
            MENU_ACTION.DisplayAllStudents,
            MENU_ACTION.DisplayStudentsByGrade,
            MENU_ACTION.DisplayAllBooks,
            MENU_ACTION.DisplayBooksByYear,

            // Find
            MENU_ACTION.FindBookById,
            MENU_ACTION.FindBookByTitle,
            MENU_ACTION.FindStudentById,
            MENU_ACTION.FindStudentsByRollNumber,

            // Remove
            MENU_ACTION.RemoveStudentById,
            MENU_ACTION.RemoveBookById,
            MENU_ACTION.DecreaseBookStock,
            MENU_ACTION.RemoveAllStudents,
            MENU_ACTION.RemoveAllBooks,

            //Back
            MENU_ACTION.Back,

            // Exit
            MENU_ACTION.Exit
        };

        // using switch case to match Menu Action enum options to the markup text thats supposed to be displayed
        // in selectionPrompt (Ansi Console).
        public static string ToDisplayText(MENU_ACTION action) => action switch
        {
            // Add
            MENU_ACTION.AddStudent => "[green]Add a student[/]",
            MENU_ACTION.AddBook => "[green]Add a book[/]",
            MENU_ACTION.IncreaseBookStock => "[green]Increase Book's Stock[/]",

            // Library
            MENU_ACTION.BorrowBook => "[green]Borrow a book[/]",
            MENU_ACTION.ReturnBook => "[green]Return a book[/]",

            // Update
            MENU_ACTION.UpdateStudentGrade => "[yellow]Update student's grade[/]",

            // Display
            MENU_ACTION.DisplayBorrowedBooks => "[cyan]Display borrowed books[/]",
            MENU_ACTION.DisplayAllStudents => "[cyan]Display all students[/]",
            MENU_ACTION.DisplayStudentsByGrade => "[cyan]Display students by grade[/]",
            MENU_ACTION.DisplayAllBooks => "[cyan]Display all books[/]",
            MENU_ACTION.DisplayBooksByYear => "[cyan]Display books by year[/]",

            // Find
            MENU_ACTION.FindBookById => "[magenta]Find book by id[/]",
            MENU_ACTION.FindBookByTitle => "[magenta]Find book by title[/]",
            MENU_ACTION.FindStudentById => "[magenta]Find student by id[/]",
            MENU_ACTION.FindStudentsByRollNumber => "[magenta]Find students by roll number[/]",

            // Remove
            MENU_ACTION.RemoveStudentById => "[red]Remove student by id[/]",
            MENU_ACTION.RemoveBookById => "[red]Remove book by id[/]",
            MENU_ACTION.DecreaseBookStock => "[red]Decrease Book's Stock[/]",
            MENU_ACTION.RemoveAllStudents => "[red]Remove all students[/]",
            MENU_ACTION.RemoveAllBooks => "[red]Remove all books[/]",

            //Back
            MENU_ACTION.Back => "[silver]Back[/]",

            // Exit
            MENU_ACTION.Exit => "[grey]Exit[/]",

            _ => action.ToString()
        };

        public static Dictionary<MENU_ACTION, Action> ActionsMap = new() // storing all action enum items as key, and actual Action (method reference) as the value.
        {
            // Library
            [MENU_ACTION.BorrowBook] = BookMenuActions.BorrowBook,
            [MENU_ACTION.ReturnBook] = BookMenuActions.ReturnBook,
            [MENU_ACTION.DisplayBorrowedBooks] = BookMenuActions.DisplayBorrowedBooks,

            // Add
            [MENU_ACTION.AddStudent] = StudentMenuActions.AddStudentAction,
            [MENU_ACTION.AddBook] = BookMenuActions.AddBook,
            [MENU_ACTION.IncreaseBookStock] = BookMenuActions.IncrementBookStock,

            // Update
            [MENU_ACTION.UpdateStudentGrade] = StudentMenuActions.ModifyGrade,

            // Display
            [MENU_ACTION.DisplayAllStudents] = StudentManager.DisplayAllStudents,
            [MENU_ACTION.DisplayStudentsByGrade] = StudentManager.DisplayStudentsByGrade,
            [MENU_ACTION.DisplayAllBooks] = BookManager.DisplayAllBooks,
            [MENU_ACTION.DisplayBooksByYear] = BookManager.DisplayBooksByYear,

            // Find
            [MENU_ACTION.FindStudentById] = StudentMenuActions.FindStudentByIdAction,
            [MENU_ACTION.FindStudentsByRollNumber] = StudentMenuActions.FindStudentsByRollNum,
            [MENU_ACTION.FindBookById] = BookMenuActions.FindBookById,
            [MENU_ACTION.FindBookByTitle] = BookMenuActions.FindBookByTitle,

            // Remove
            [MENU_ACTION.RemoveStudentById] = StudentMenuActions.RemoveStudentByIdAction,
            [MENU_ACTION.RemoveBookById] = BookMenuActions.RemoveBookById,
            [MENU_ACTION.DecreaseBookStock] = BookMenuActions.DecrementBookStock,
            [MENU_ACTION.RemoveAllStudents] = StudentMenuActions.RemoveAllStudents,
            [MENU_ACTION.RemoveAllBooks] = BookMenuActions.RemoveAllBooks
        };

    }
}
