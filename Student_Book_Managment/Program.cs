using Student_Book_Managment.Enums;
using Student_Book_Managment.Models.Books;
using Student_Book_Managment.Services;
using Student_Book_Managment.Services.Managers;
using Student_Managment.Models;

StudentManager.Initialize(); // InitilizeAsync method reads the data from the json files asynchronously, and refills the collections of manager classes.
BookManager.Initialize();

foreach (Student student in StudentManager.GetAllStudents()) // looping over students list
{
    HashSet<Book> linkedBooks = new HashSet<Book>(); // creating a hashset for each student

    foreach (Book deserializedBook in student.BorrowedBooks) // looping over each students borrowed books book objects
    {
        if (BookManager.GetBookById(deserializedBook.Id, out Book? canonicalBook) && canonicalBook is not null) // checking if getbookbyid found books with deserialized books id
        {
            canonicalBook.BorrowedByStudentId = student.Id; // if so, we set each books borrowedbystudentid property to student.id
            linkedBooks.Add(canonicalBook); // we add that book into linkedBooks (students borrowed books set)
            LibraryManager.SetBorrower(canonicalBook.Id, student.Id);
        }
    }

    student.BorrowedBooks = linkedBooks; // set borrowed books to re referenced books set.
}

SCREEN screen = SCREEN.Role;

while (screen is not SCREEN.Exit)
{
    screen = screen switch
    {
        SCREEN.Role => ScreenFlow.RoleScreen(),
        SCREEN.Auth => ScreenFlow.AuthScreen(),
        SCREEN.Menu => ScreenFlow.MenuScreen(),
        _ => SCREEN.Exit
    };
}