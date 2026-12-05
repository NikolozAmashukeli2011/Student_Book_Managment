using Student_Book_Managment.DataHandlers;
using Student_Book_Managment.Helpers.Printers;
using Student_Book_Managment.Helpers.Printers.TableStyles;
using Student_Book_Managment.Helpers.UI.Printers;
using Student_Book_Managment.Models.Books;
namespace Student_Book_Managment.Services.Managers
{
    static class BookManager // Manager class, which contains multiple data structures for fast lookups, and methods that operate on books data.
    {
        public static HashSet<Book> SetOfBooks = new HashSet<Book>();
        public static Dictionary<string, HashSet<Book>> AuthorToBooksSetMap = new Dictionary<string, HashSet<Book>>(StringComparer.OrdinalIgnoreCase);
        public static Dictionary<string, Book> TitleToBookMap = new Dictionary<string, Book>(StringComparer.OrdinalIgnoreCase);
        public static Dictionary<int, Book> IdToBookMap = new Dictionary<int, Book>();
        public static SortedList<int, HashSet<Book>> YearToBooksSortedList = new SortedList<int, HashSet<Book>>();
        private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "data", "books.json"); // appContent.basedirectory -> current directory. data -> subfolder. 
                                                                                                                // books.json -> json file. 

        public static void Initialize()
        {
            BookStorageData data = JsonFIleStorage.Load<BookStorageData>(FilePath);

            Book.Count = data.IdCount;

            foreach (Book b in data.Books) // looping over BookStorageData.Books IEnumerable and refilling collections.
            {
                AddToAll(b);
            }
        }

        public static bool SaveAll() => JsonFIleStorage.Save(new BookStorageData(Book.Count, SetOfBooks), FilePath);

        private static void AddToAll(Book b)
        {
            if (!AuthorToBooksSetMap.TryGetValue(b.Author, out HashSet<Book>? booksSet)) // if failed to get the value, we create a brand new hashset and set it as value
            {
                booksSet = new HashSet<Book>();
                AuthorToBooksSetMap[b.Author] = booksSet;
            }

            if (!YearToBooksSortedList.TryGetValue(b.YearOfPublish, out HashSet<Book>? booksByYear)) // same here
            {
                booksByYear = new HashSet<Book>();
                YearToBooksSortedList[b.YearOfPublish] = booksByYear;
            }

            // adding to collections
            booksSet.Add(b);
            booksByYear.Add(b);
            SetOfBooks.Add(b);
            TitleToBookMap.Add(b.Title, b);
            IdToBookMap.Add(b.Id, b);
        }

        private static bool BookExists(Book b) => TitleToBookMap.ContainsKey(b.Title);

        public static bool IsEmpty() => SetOfBooks.Count is 0;

        public static bool AddBook(Book book)
        {
            if (BookExists(book))
            {
                return false;
            }
            else
            {
                AddToAll(book);
                SaveAll();
                return true;
            }
        }

        public static bool IncreaseStock(Book b, int amount)
        {
            if (amount <= 0) return false;

            if (BookExists(b))
            {
                b.Stock += amount;
                SaveAll();
                return true;
            }

            return false;
        }

        public static bool DecreaseStock(Book b, int amount)
        {
            if (amount <= 0) return false;
            if (!BookExists(b)) return false;

            if (amount > b.Stock)
            {
                return false;
            }
            else
            {
                b.Stock -= amount;
                SaveAll();
                return true;
            }
        }

        public static bool IdIsValid(int id) => IdToBookMap.ContainsKey(id);

        public static void DisplayAllBooks()
        {
            if (SetOfBooks.Count == 0)
            {
                MarkupPrinter.PrintError("There are no books.");
            }
            else
            {
                MarkupPrinter.PrintColoredHeader("BOOKS", MethodStyles.DisplayStyles);

                foreach (Book book in SetOfBooks)
                {
                    TablePrinter.PrintObj(book, MethodStyles.DisplayStyles);
                }
            }

        }

        public static void DisplayBooksByYear()
        {
            if (YearToBooksSortedList.Count == 0)
            {
                MarkupPrinter.PrintError("There are no books.");
            }
            else
            {
                MarkupPrinter.PrintColoredHeader("BOOKS BY YEAR", MethodStyles.DisplayStyles);

                foreach ((int year, HashSet<Book> books) in YearToBooksSortedList)
                {
                    MarkupPrinter.PrintColoredHeader($"{year}", MethodStyles.DisplayStyles);

                    foreach (Book book in books)
                    {
                        TablePrinter.PrintObj(book, MethodStyles.DisplayStyles);
                    }
                }
            }
        }

        public static bool GetBookByTitle(string title, out Book? foundBook)
        {
            TitleToBookMap.TryGetValue(title, out foundBook);
            return foundBook != null;
        }

        public static bool GetBookById(int id, out Book? foundBook)
        {
            IdToBookMap.TryGetValue(id, out foundBook);
            return foundBook != null;
        }

        public static bool RemoveBook(Book book)
        {
            if (BookExists(book))
            {
                AuthorToBooksSetMap.TryGetValue(book.Author, out HashSet<Book>? authorSet);

                if (authorSet?.Count <= 1)
                {
                    AuthorToBooksSetMap.Remove(book.Author);
                }
                else
                {
                    authorSet?.Remove(book);
                }

                YearToBooksSortedList.TryGetValue(book.YearOfPublish, out HashSet<Book>? yearSet);

                if (yearSet?.Count <= 1)
                {
                    YearToBooksSortedList.Remove(book.YearOfPublish);
                }
                else
                {
                    yearSet?.Remove(book);
                }

                SetOfBooks.Remove(book);
                TitleToBookMap.Remove(book.Title);
                IdToBookMap.Remove(book.Id);

                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool RemoveAllBooks()
        {
            if (SetOfBooks.Count > 0)
            {
                SetOfBooks.Clear();
                TitleToBookMap.Clear();
                IdToBookMap.Clear();
                AuthorToBooksSetMap.Clear();
                YearToBooksSortedList.Clear();
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
