namespace Student_Book_Managment.Models.Loans
{
    public class LoanStorageData
    {
        public IEnumerable<Loan> Loans { get; set; } = [];

        public LoanStorageData() { }

        public LoanStorageData(List<Loan> loans)
        {
            Loans = loans;
        }
    }
}
