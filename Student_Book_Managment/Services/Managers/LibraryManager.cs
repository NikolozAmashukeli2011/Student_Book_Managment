using Student_Book_Managment.Exceptions;
using Student_Book_Managment.Helpers.Printers;
using Student_Book_Managment.Helpers.Printers.TableStyles;
using Student_Book_Managment.Helpers.UI.Printers;
using Student_Book_Managment.Models.Books;
using Student_Managment.Models;

namespace Student_Book_Managment.Services.Managers
{
    internal static class LibraryManager // Separate Manager for the library, needed to fix the gap with book modification and borrowing status modification.
    {
        // Dictionary with key of book id, and value of the student id who has borrowed it.
        private static readonly Dictionary<int, int> BookIdToBorrowerId = new Dictionary<int, int>();

        public static bool BorrowBook(Student student, Book book)
        {
            if (book.BorrowedByStudentId is null) // if no one is borrowing this book currently, we set the property to student.id.
            {
                book.BorrowedByStudentId = student.Id;

                if (BookIdToBorrowerId.ContainsKey(book.Id)) // if the key of book.id already exists, we modify its value to student.id.
                {
                    BookIdToBorrowerId[book.Id] = student.Id;
                }
                else
                {
                    BookIdToBorrowerId.Add(book.Id, student.Id); // otherwise, we create a brand new kvp.
                }

                student.BorrowedBooks.Add(book); // adding book object to borrowed books property of the student.
                return DataStore.SaveAll();
            }
            else if (book.BorrowedByStudentId == student.Id)  // if the student who is trying to borrow this book is already borrowing this book,
            // or book's borrowedByStudentId isnt null, meaning it is borrowed by someone else, we throw an exception.
            {
                throw new BookBorrowedException("You have already borrowed this book.");
            }
            else
            {
                throw new BookBorrowedException($"Book is already borrowed by student with id: {book.BorrowedByStudentId}.");
            }
        }

        public static bool ReturnBook(Student student, int bookId)
        {
            BookManager.GetBookById(bookId, out Book? book);

            if (student.BorrowedBooks.Remove(book!)) // .Remove() on collections returns true if element is successfully found and removed
            {
                book!.BorrowedByStudentId = null;   // so here, if student.BorrowedBooks.Remove() was successfull, we set books borrowedByStudentId to null.
                BookIdToBorrowerId.Remove(bookId); // BookIdToBorrowerId dictionary gets kvp with key of bookId removed.
                return DataStore.SaveAll();
            }
            else
            {
                return false; // otherwise we return false false.
            }
        }

        public static void SetBorrower(int bookId, int studentId)
        {
            BookIdToBorrowerId[bookId] = studentId;
        }

        public static void ClearBorrower(int bookId)
        {
            BookIdToBorrowerId.Remove(bookId);
        }

        public static bool RemoveBook(Book book)
        {
            if (BookIdToBorrowerId.TryGetValue(book.Id, out int borrowerId)) // If this book has a borrowed id, meaning it has been borowed by a student
            {
                if (StudentManager.FindStudentById(borrowerId, out Student? student)) // then find the borrower by borrowed id
                {
                    student!.BorrowedBooks.Remove(book); // and remove the book from that students borrowed books property
                }
            }

            BookManager.RemoveBook(book); // removing books from bookmanager collections
            BookIdToBorrowerId.Remove(book.Id); // removing the kvp of book id to borrower id

            return DataStore.SaveAll(); // saving the changes to the files
        }

        public static bool RemoveAllBooks()
        {
            BookIdToBorrowerId.Clear();
            StudentManager.RemoveAllBorrowedBooks();
            BookManager.RemoveAllBooks();
            return DataStore.SaveAll();
        }

        public static void DisplayBorrowedBooks(Student student)
        {
            if (student.BorrowedBooks.Count is 0)
            {
                MarkupPrinter.PrintError("Student hasn't borrowed any books!\n");
            }
            else
            {
                MarkupPrinter.PrintColoredHeader("Borrowed Books", MethodStyles.DisplayStyles);

                foreach (Book book in student.BorrowedBooks)
                {
                    TablePrinter.PrintObj(book, MethodStyles.DisplayStyles);
                }
            }
        }

    }
}
