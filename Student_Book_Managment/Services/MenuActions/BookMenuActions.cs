using Student_Book_Managment.Exceptions;
using Student_Book_Managment.Helpers.Printers;
using Student_Book_Managment.Helpers.Printers.TableStyles;
using Student_Book_Managment.Helpers.Prompters;
using Student_Book_Managment.Helpers.UI.Printers;
using Student_Book_Managment.Models.Books;
using Student_Book_Managment.Services.Managers;

namespace Student_Book_Managment.Services.MenuActions
{
    static class BookMenuActions // MenuAction folder contains 2 static classes (Book and Student MenuActions) that have actual complete methods,
                                 // meaning: getting user input, calling manager methods, and displaying text based on the result.
    {
        public static void AddBook()
        {
            Book book = BookPrompter.PromptBook();

            bool success = BookManager.AddBook(book);

            if (success)
            {
                MarkupPrinter.PrintSuccess("\nBook added successfully!");
                TablePrinter.PrintObj(book, MethodStyles.AddStyles);
            }
            else
            {
                MarkupPrinter.PrintError("\nAdding the book failed!");
            }
        }

        public static void BorrowBook()
        {
            if (BookManager.IsEmpty()) // if book managers collections are empty, there are no books, therefore user cant borrow a book
            {
                MarkupPrinter.PrintError("\nThere are no Books!");
                return;
            }

            int bookId = BookPrompter.PromptId(); // getting users inputted id

            if (!BookManager.IdIsValid(bookId)) // if id is not valid, meaning there are no books with that id, we log the error text and return.
            {
                MarkupPrinter.PrintError($"Book with id: {bookId} doesn't exist!\n");
                return;
            }

            BookManager.GetBookById(bookId, out Book? book); // getting book by book id (id is valid since invalid id check happens before this call)

            try
            {
                // passing session.currentstudent as the student param since only current student can run borrow, return, & display borrowed books
                if (LibraryManager.BorrowBook(Session.CurrentStudent!, book!)) 
                {
                    MarkupPrinter.PrintSuccess($"{Session.CurrentStudent!.Name} borrowed {book!.Title} successfully!");
                }
                else
                {
                    MarkupPrinter.PrintError("Borrowing failed!");
                }
            }
            catch (BookBorrowedException ex)
            {
                MarkupPrinter.PrintError($"{ex.Message}. Thrown at: {ex.ThrownAt}");
            }
        }

        public static void ReturnBook()
        {
            if (Session.CurrentStudent!.BorrowedBooks.Count == 0)
            {
                MarkupPrinter.PrintError("\nYou haven't borrowed any books!");
                return;
            }

            int bookId = BookPrompter.PromptId();

            if (!BookManager.IdIsValid(bookId))
            {
                MarkupPrinter.PrintError($"\nBook with id: {bookId} Couldn't be found!");
                return;
            }

            if (LibraryManager.ReturnBook(Session.CurrentStudent!, bookId))
            {
                MarkupPrinter.PrintSuccess("\nBook returned successfully!");
            }
            else
            {
                MarkupPrinter.PrintError("\nYou haven't even borrowed this book!");
            }
        }

        public static void DisplayBorrowedBooks() => LibraryManager.DisplayBorrowedBooks(Session.CurrentStudent!);

        public static void FindBookByTitle()
        {
            if (BookManager.IsEmpty())
            {
                MarkupPrinter.PrintError("\nThere are no Books!");
                return;
            }

            string title = BookPrompter.PromptTitle();

            if (BookManager.GetBookByTitle(title, out Book? foundBook))
            {
                MarkupPrinter.PrintSuccess("\nBook found!");
                TablePrinter.PrintObj(foundBook!, MethodStyles.FindStyles);
            }
            else
            {
                MarkupPrinter.PrintError($"\nBook with title: {title} couldn't be found.");
            }
        }

        public static void FindBookById()
        {
            if (BookManager.IsEmpty())
            {
                MarkupPrinter.PrintError("\nThere are no Books!");
                return;
            }

            int id = BookPrompter.PromptId();

            if (BookManager.GetBookById(id, out Book? foundBook))
            {
                MarkupPrinter.PrintSuccess("\nBook found!");
                TablePrinter.PrintObj(foundBook!, MethodStyles.FindStyles);
            }
            else
            {
                MarkupPrinter.PrintError($"\nBook with id: {id} couldn't be found.");
            }
        }

        public static void RemoveBookById()
        {
            if (BookManager.IsEmpty())
            {
                MarkupPrinter.PrintError("\nThere are no Books!");
                return;
            }

            int id = BookPrompter.PromptId(); 

            if (BookManager.GetBookById(id, out Book? foundBook)) 
            {
                bool success = LibraryManager.RemoveBook(foundBook!);

                if (success)
                {
                    MarkupPrinter.PrintSuccess("\nBook removed successfully!");
                    TablePrinter.PrintObj(foundBook!, MethodStyles.RemoveStyles);
                }
                else
                {
                    MarkupPrinter.PrintError($"\nRemoving the book failed!");
                }
            }
            else
            {
                MarkupPrinter.PrintError($"\nBook with id: {id} couldn't be found.");
            }

        }

        public static void RemoveAllBooks()
        {
            if (BookManager.IsEmpty())
            {
                MarkupPrinter.PrintError("\nThere are no Books!");
                return;
            }

            bool sure = PromptPrinter.SelectionPromptConfirm();

            if (sure)
            {
                if (LibraryManager.RemoveAllBooks())
                {
                    MarkupPrinter.PrintSuccess("\nBooks removed successfully!");
                }
                else
                {
                    MarkupPrinter.PrintError("\nRemoving the books failed!");
                }
            }
        }

    }
}
