using Student_Book_Managment.Enums;

namespace Student_Book_Managment.Helpers.UI
{
    public static class ResultMessages
    {
        public static string ToMarkup(BORROW_RESULT result, int availableStock) => result switch
        {
            BORROW_RESULT.Success => "[green]Book borrowed successfully![/]",
            BORROW_RESULT.InvalidAmount => "[red]Amount of book to borrow must be greater than 0.[/]",
            BORROW_RESULT.NotEnoughStock => $"[red]Amount of books to borrow cannot be greater than the books stock: {availableStock}.[/]",
            BORROW_RESULT.SaveFailed => "[red]The book was borrowed, but saving the data failed.[/]",
            _ => result.ToString()
        };

        public static string ToMarkup(RETURN_RESULT result) => result switch
        {
            RETURN_RESULT.Success => "[green]Book returned successfully![/]",
            RETURN_RESULT.InvalidId => "[red]Book couldn't be found.[/]",
            RETURN_RESULT.NotLoaned => "[red]You haven't even borrowed this book.[/]",
            RETURN_RESULT.ExceedsLoan => "[red]You can't return more than you have borrowed.[/]",
            RETURN_RESULT.InvalidAmount => "[red]Amount of books to return must be greater than 0.[/]",
            RETURN_RESULT.SaveFailed => "[red]The book was returned, but saving the data failed.[/]",
            _ => result.ToString()
        };

    }
}
