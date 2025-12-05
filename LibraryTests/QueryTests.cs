using LibraryCore;
using Xunit;

namespace LibraryTests;

public class QueryTests
{
    [Fact]
    public void GetAvailableBooks_ShouldReturnBooksWithCopies()
    {
        var library = new Library();
        library.RegisterBook("B001", "Clean Code", "Robert Martin", 1);
        library.RegisterBook("B002", "The Pragmatic Programmer", "David Thomas", 2);
        library.RegisterUser("U001", "Juan Perez");
        library.LoanBook("B001", "U001");

        var available = library.GetAvailableBooks();

        Assert.Single(available);
        Assert.Equal("B002", available.First().Code);
    }

    [Fact]
    public void GetLoanedBooks_ShouldReturnActiveLoanInfo()
    {
        var library = new Library();
        library.RegisterBook("B001", "Clean Code", "Robert Martin", 2);
        library.RegisterUser("U001", "Juan Perez");
        library.LoanBook("B001", "U001");

        var loaned = library.GetLoanedBooks();

        Assert.Single(loaned);
        Assert.Equal("B001", loaned.First().BookCode);
        Assert.Equal("U001", loaned.First().UserCode);
        Assert.Equal("Juan Perez", loaned.First().UserName);
    }

    [Fact]
    public void GetUserLoanHistory_ShouldReturnAllLoans()
    {
        var library = new Library();
        library.RegisterBook("B001", "Clean Code", "Robert Martin", 2);
        library.RegisterBook("B002", "The Pragmatic Programmer", "David Thomas", 2);
        library.RegisterUser("U001", "Juan Perez");

        library.LoanBook("B001", "U001");
        library.LoanBook("B002", "U001");
        library.ReturnBook("B001", "U001");

        var history = library.GetUserLoanHistory("U001");

        Assert.Equal(2, history.Count());
        Assert.Contains(history, l => l.BookCode == "B001" && l.IsReturned);
        Assert.Contains(history, l => l.BookCode == "B002" && !l.IsReturned);
    }
}