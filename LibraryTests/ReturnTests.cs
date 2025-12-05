using LibraryCore;
using Xunit;

namespace LibraryTests;

public class ReturnTests
{
    private readonly Library _library;

    public ReturnTests()
    {
        _library = new Library();
        _library.RegisterBook("B001", "Clean Code", "Robert Martin", 2);    
        _library.RegisterUser("U001", "Juan Perez");
    }

    [Fact]
    public void ReturnBook_WithValidLoan_ShouldMarkAsReturned()
    {
        _library.LoanBook("B001", "U001");

        var loan = _library.ReturnBook("B001", "U001");

        Assert.True(loan.IsReturned);
        Assert.NotNull(loan.ReturnDate);
    }

    [Fact]
    public void ReturnBook_ShouldIncreaseAvailableCopies()
    {
        _library.LoanBook("B001", "U001");
        var bookBefore = _library.GetBook("B001");
        Assert.Equal(1, bookBefore!.AvailableCopies);

        _library.ReturnBook("B001", "U001");

        var bookAfter = _library.GetBook("B001");
        Assert.Equal(2, bookAfter!.AvailableCopies);
    }

    [Fact]
    public void ReturnBook_WithNoActiveLoan_ShouldThrowException()
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => _library.ReturnBook("B001", "U001"));

        Assert.Equal("No existe un prestamo activo de B001 para el usuario U001", exception.Message);
    }

    [Fact]
    public void ReturnBook_AlreadyReturned_ShouldThrowException()
    {
        _library.LoanBook("B001", "U001");
        _library.ReturnBook("B001", "U001");

        var exception = Assert.Throws<InvalidOperationException>(
            () => _library.ReturnBook("B001", "U001"));

        Assert.Equal("No existe un prestamo activo de B001 para el usuario U001", exception.Message);
    }
}