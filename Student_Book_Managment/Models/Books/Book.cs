using Student_Book_Managment.Attributes;
using Student_Book_Managment.Exceptions;

namespace Student_Book_Managment.Models.Books
{
    internal class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int _Stock = 1;
        public int Stock
        {
            get
            {
                return _Stock;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("Stock cant be negative.");
                }
                else
                {
                    _Stock = value;
                }
            }
        }
        private static int _Count = 0;

        [HideInTable]
        public static int Count
        {
            get
            {
                return _Count;
            }
            set
            {
                _Count = Math.Max(_Count, value); // preventing id count from decreasing, it must only go up by 1 when constructor is called, and never decreased.
            }
        }
        private int _YearOfPublish;
        public int YearOfPublish
        {
            get
            {
                return _YearOfPublish;
            }

            set
            {
                if (value < 1 || value > DateTime.Now.Year)
                {
                    throw new YearInvalidException();
                }
                else
                {
                    _YearOfPublish = value;
                }
            }
        }

        public Book() {}

        public Book(string title, string author, int stock, int yearOfPublish)
        {
            Count++;
            Id = Count;
            Title = title;
            Author = author;
            Stock = stock;
            YearOfPublish = yearOfPublish;
        }

        public override string ToString() => $"Id: {Id}, Title: {Title}, Author: {Author}, Stock: {Stock}, Year Of Publish: {YearOfPublish}.\n";
   
    }
}
