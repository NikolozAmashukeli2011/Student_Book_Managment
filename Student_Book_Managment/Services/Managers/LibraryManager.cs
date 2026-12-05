using Student_Book_Managment.DataHandlers;
using Student_Book_Managment.Enums;
using Student_Book_Managment.Helpers.Printers;
using Student_Book_Managment.Helpers.Printers.TableStyles;
using Student_Book_Managment.Helpers.UI.Printers;
using Student_Book_Managment.Helpers.UI.Styles;
using Student_Book_Managment.Models.Books;
using Student_Book_Managment.Models.Loans;
using Student_Managment.Models;

namespace Student_Book_Managment.Services.Managers
{
    internal static class LibraryManager // Separate Manager for the library, needed to fix the gap with book modification and borrowing status modification.
    {
        private static readonly Dictionary<(int, int), Loan> StudentBookIdToLoanMap = []; // storing student id and borrowed books id tuple as key, and Loan as the value.

        private static List<Loan> LoanList => StudentBookIdToLoanMap.Values.ToList();

        private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "data", "loans.json");

        public static void Initialize()
        {
            LoanStorageData data = JsonFIleStorage.Load<LoanStorageData>(FilePath);

            foreach (Loan loan in data.Loans)
            {
                StudentBookIdToLoanMap.Add((loan.StudentId, loan.BookId), loan);
            }
        }

        public static bool SaveAll() => JsonFIleStorage.Save(new LoanStorageData(LoanList), FilePath);

        public static BORROW_RESULT BorrowBook(Student student, Book book, int amount)
        {
            if (amount <= 0)
            {
                return BORROW_RESULT.InvalidAmount;
            }

            if (!BookManager.DecreaseStock(book, amount)) // if the passed in amount isnt valid (more than books stock), we return not enough stock
            {
                return BORROW_RESULT.NotEnoughStock;
            }

            (int, int) tuple = (student.Id, book.Id);

            if (StudentBookIdToLoanMap.TryGetValue(tuple, out Loan? loan)) // if kvp exists, we modify value, and set it again
            {
                loan = loan with { Amount = loan.Amount + amount };
                StudentBookIdToLoanMap[tuple] = loan;
            }
            else
            {
                StudentBookIdToLoanMap.Add(tuple, new Loan(student.Id, book.Id, amount)); // else we create a new kvp
            }

            return DataStore.SaveAll() ? BORROW_RESULT.Success : BORROW_RESULT.SaveFailed;
        }

        public static RETURN_RESULT ReturnBook(Student student, int bookId, int returnAmount)
        {
            (int, int) tuple = (student.Id, bookId);

            if (!BookManager.GetBookById(bookId, out Book? book)) return RETURN_RESULT.InvalidId; // if id isnt valid (book with that id doesn't exist, we return invalid id

            if (!StudentBookIdToLoanMap.TryGetValue(tuple, out Loan? loan)) return RETURN_RESULT.NotLoaned; // if student hasnt loaned that book, we return not loaned

            if (returnAmount > loan.Amount) return RETURN_RESULT.ExceedsLoan; // if amount of books copy user is trying to return is more than the amount user has loaned, we return exceeds loan

            if (returnAmount <= 0) return RETURN_RESULT.InvalidAmount; // if amount of books user wants to return is 0 or negative, return invalid amount

            // so here id is valid, student has actually loaned that book, and the amount parameter is valid

            BookManager.IncreaseStock(book!, returnAmount); // increasing the stock of the book that the student returned by how many of the copy he has returned

            loan = loan with { Amount = loan.Amount - returnAmount }; // loan = loan with creates a brand new loan with amount reduced

            if (loan.Amount is 0) // if reduced loan amount is equal to 0, that means the student returned every copy of book, so we remove it from the dictionary
            {
                StudentBookIdToLoanMap.Remove(tuple);
            }
            else
            {
                StudentBookIdToLoanMap[tuple] = loan; // else we set the loan to the loan with reduced amount
            }

            return DataStore.SaveAll() ? RETURN_RESULT.Success : RETURN_RESULT.SaveFailed;
        }

        public static bool RemoveBook(Book book)
        {
            if (!BookManager.RemoveBook(book)) return false;

            foreach (Loan loan in LoanList)
            {
                if (loan.BookId == book.Id)
                {
                    StudentBookIdToLoanMap.Remove((loan.StudentId, book.Id));
                }
            }

            return DataStore.SaveAll();
        }

        public static bool RemoveAllBooks()
        {
            StudentBookIdToLoanMap.Clear(); // clearing the dictionary
            BookManager.RemoveAllBooks(); // removing all the books from bookmanager
            return DataStore.SaveAll(); // saving to json files
        }

        public static bool RemoveAllStudents()
        {
            if (StudentManager.IsEmpty()) // if there are no students to remove return false
            {
                return false;
            }

            if (!StudentManager.RemoveAllStudents()) // if clearing the studentmanagers collections failed, return false
            {
                return false;
            }

            foreach (Loan l in LoanList) // looping over loans
            {
                if (!BookManager.GetBookById(l.BookId, out Book? book)) // if book cant be found, skip the iteration
                {
                    continue;
                }

                BookManager.IncreaseStock(book!, l.Amount); // increasing the books count by how much of its copy was borrowed
            }

            StudentBookIdToLoanMap.Clear(); // clearing loan map
            return DataStore.SaveAll();
        }

        public static bool HasBorrowed(int studentId, out Loan? found)
        {
            found = LoanList.FirstOrDefault(l => l.StudentId == studentId);
            return found != null;
        }

        public static void DisplayBorrowedBooks(Student student)
        {
            // checking if loan list contains a loan whose student id property matches passed in students id, if so, we add it to studentloans list
            List<Loan> studentLoans = LoanList.Where(l => l.StudentId == student.Id).ToList();

            if (studentLoans.Count is 0) // if theres not even 1 loan whose student id matches the passed in students id, we print error and return
            {
                MarkupPrinter.PrintError("Student hasn't borrowed any books!\n");
                return;
            }

            MarkupPrinter.PrintColoredHeader("BORROWED BOOKS", MethodStyles.DisplayStyles);

            foreach (Loan loan in studentLoans) // looping over students loan, getting book id property out of loan and filtering bookmanagers collection to get the book object
            {
                if (BookManager.GetBookById(loan.BookId, out Book? book))
                {
                    BorrowedBooksRow row = new BorrowedBooksRow(book!.Id, book!.Title, book.Author, book.YearOfPublish, loan.Amount);

                    TablePrinter.PrintObj(row, MethodStyles.DisplayStyles);
                }
            }
        }

    }
}
