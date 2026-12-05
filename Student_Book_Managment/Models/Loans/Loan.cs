namespace Student_Book_Managment.Models.Loans
{
    public record Loan
    {
        public int StudentId { get; init; }
        public int BookId { get; init; }
        public int Amount { get; init; }

        public Loan(int studentId, int bookId, int amount)
        {
            StudentId = studentId;
            BookId = bookId;
            Amount = amount;
        }
    }
}
