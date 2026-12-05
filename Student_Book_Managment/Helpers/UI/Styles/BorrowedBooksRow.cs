namespace Student_Book_Managment.Helpers.UI.Styles
{
    public record BorrowedBooksRow
    {
        public int Id { get; set; }
        public string Title { get; init; } = string.Empty;
        public string Author { get; init; } = string.Empty;
        public int YearOfPublish { get; init; }
        public int Amount { get; init; }

        public BorrowedBooksRow(int id, string title, string author, int yearOfPublish, int amount)
        {
            Id = id;
            Title = title;
            Author = author;
            YearOfPublish = yearOfPublish;
            Amount = amount;
        }
    }
}
