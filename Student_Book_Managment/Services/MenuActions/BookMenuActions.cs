using Student_Book_Managment.Enums;
using Student_Book_Managment.Helpers.Printers;
using Student_Book_Managment.Helpers.Printers.TableStyles;
using Student_Book_Managment.Helpers.Prompters;
using Student_Book_Managment.Helpers.UI;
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

        private static void ModifyStock(bool increase = true)
        {
            int bookId = BookPrompter.PromptId();

            bool success = BookManager.GetBookById(bookId, out Book? foundBook);

            Func<Book, int, bool> method = increase ? BookManager.IncreaseStock : BookManager.DecreaseStock;

            string txt = increase ? "increment" : "decrement";

            if (success)
            {
                int amount = BookPrompter.PromptStock();

                if (method(foundBook!, amount))
                {
                    MarkupPrinter.PrintSuccess($"\n{foundBook!.Title}'s Stock {txt}ed successfully!");
                }
                else
                {
                    string errTxt = $"Failed to {txt} the stock!";
                    MarkupPrinter.PrintError(errTxt);
                }
            }
            else
            {
                MarkupPrinter.PrintError("\nBook Couldn't be found!");
            }
        }

        public static void IncrementBookStock() => ModifyStock();

        public static void DecrementBookStock() => ModifyStock(increase: false);

        public static void BorrowBook()
        {
            if (BookManager.IsEmpty()) // if book managers collections are empty, there are no books, therefore user cant borrow a book
            {
                MarkupPrinter.PrintError("\nThere are no Books!");
                return;
            }

            int bookId = BookPrompter.PromptId(); // getting users inputted id

            if (!BookManager.GetBookById(bookId, out Book? book)) // if book cant be found, that means id is not valid, we log the error text and return.
            {
                MarkupPrinter.PrintError($"Book with id: {bookId} doesn't exist!\n");
                return;
            }

            int amount = BookPrompter.PromptStock(); // getting stocks amount

            BORROW_RESULT result = LibraryManager.BorrowBook(Session.CurrentStudent!, book!, amount); // capturing borrowing results

            string markup = ResultMessages.ToMarkup(result, book!.Stock); // storing markup

            MarkupPrinter.PrintMarkup(markup); 
        }

        public static void ReturnBook()
        {
            if (!LibraryManager.HasBorrowed(Session.CurrentStudent!.Id, out _))
            {
                MarkupPrinter.PrintError("\nYou haven't borrowed any books!");
                return;
            }

            int bookId = BookPrompter.PromptId();

            int amount = BookPrompter.PromptStock();

            RETURN_RESULT result = LibraryManager.ReturnBook(Session.CurrentStudent!, bookId, amount);

            string markup = ResultMessages.ToMarkup(result);

            MarkupPrinter.PrintMarkup(markup);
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
