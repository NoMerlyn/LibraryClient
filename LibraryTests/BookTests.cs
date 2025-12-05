using LibraryCore;
using Xunit;

namespace LibraryTests;

public class BookTests
{
    [Fact]
    public void RegisterBook_WithValidData_ShouldCreateBook()
    {
        var library = new Library();

        var book = library.RegisterBook("B001", "Clean Code", "Robert Martin", 3);

        Assert.NotNull(book);
        Assert.Equal("B001", book.Code);
        Assert.Equal("Clean Code", book.Title);
        Assert.Equal("Robert Martin", book.Author);
        Assert.Equal(3, book.TotalCopies);
        Assert.Equal(3, book.AvailableCopies);
    }

    [Fact]
    public void RegisterBook_WithDuplicateCode_ShouldThrowException()
    {
        var library = new Library();
        library.RegisterBook("B001", "Clean Code", "Robert Martin", 3);

        var exception = Assert.Throws<InvalidOperationException>(
            () => library.RegisterBook("B001", "Otro Libro", "Otro Autor", 2));

        Assert.Equal("Ya existe un libro con el codigo B001", exception.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void RegisterBook_WithInvalidCopies_ShouldThrowException(int copies)
    {
        var library = new Library();

        var exception = Assert.Throws<ArgumentException>(
            () => library.RegisterBook("B001", "Clean Code", "Robert Martin", copies));

        Assert.Equal("La cantidad de ejemplares debe ser mayor a 0", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void RegisterBook_WithEmptyTitle_ShouldThrowException(string? title)
    {
        var library = new Library();

        Assert.Throws<ArgumentException>(
            () => library.RegisterBook("B001", title!, "Robert Martin", 3));
    }
}