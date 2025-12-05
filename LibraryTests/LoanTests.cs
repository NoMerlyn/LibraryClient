using LibraryCore;
using Xunit;

namespace LibraryTests;

public class LoanTests
{
    private readonly Library _library;

    public LoanTests()
    {
        _library = new Library();
        _library.RegisterBook("B001", "Clean Code", "Robert Martin", 2);
        _library.RegisterUser("U001", "Juan Perez");
    }

    [Fact]
    public void LoanBook_WithValidData_ShouldCreateLoan()
    {
        var loan = _library.LoanBook("B001", "U001");

        Assert.NotNull(loan);
        Assert.Equal("B001", loan.BookCode);
        Assert.Equal("U001", loan.UserCode);
        Assert.False(loan.IsReturned);
        Assert.True(loan.LoanDate <= DateTime.Now);
    }

    [Fact]
    public void LoanBook_ShouldDecreaseAvailableCopies()
    {
        _library.LoanBook("B001", "U001");

        var book = _library.GetBook("B001");
        Assert.Equal(1, book!.AvailableCopies);
    }

    [Fact]
    public void LoanBook_WithNonExistentBook_ShouldThrowException()
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => _library.LoanBook("B999", "U001"));

        Assert.Equal("No existe el libro con codigo B999", exception.Message);
    }

    [Fact]
    public void LoanBook_WithNonExistentUser_ShouldThrowException()
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => _library.LoanBook("B001", "U999"));

        Assert.Equal("No existe el usuario con codigo U999", exception.Message);
    }

    [Fact]
    public void LoanBook_WithNoAvailableCopies_ShouldThrowException()
    {
        _library.RegisterUser("U002", "Maria Lopez");
        _library.RegisterUser("U003", "Pedro Garcia");

        _library.LoanBook("B001", "U001");
        _library.LoanBook("B001", "U002");

        var exception = Assert.Throws<InvalidOperationException>(
            () => _library.LoanBook("B001", "U003"));

        Assert.Equal("No hay ejemplares disponibles del libro B001", exception.Message);
    }
}