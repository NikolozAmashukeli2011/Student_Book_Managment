namespace Student_Book_Managment.Enums
{
    public enum MENU_ACTION
    {
        // Add
        AddStudent,
        AddBook,

        // Update
        UpdateStudentGrade,

        // Library
        BorrowBook,
        ReturnBook,
        DisplayBorrowedBooks,

        // Display
        DisplayAllStudents,
        DisplayStudentsByGrade,
        DisplayAllBooks,
        DisplayBooksByYear,

        // Find
        FindBookById,
        FindBookByTitle,
        FindStudentById,
        FindStudentsByRollNumber,

        // Remove
        RemoveStudentById,
        RemoveBookById,
        RemoveAllStudents,
        RemoveAllBooks,

        // Back
        Back,

        // Exit
        Exit
    }
}
