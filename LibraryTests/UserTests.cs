using LibraryCore;
using Xunit;

namespace LibraryTests;

public class UserTests
{
    [Fact]
    public void RegisterUser_WithValidData_ShouldCreateUser()
    {
        var library = new Library();

        var user = library.RegisterUser("U001", "Juan Perez");

        Assert.NotNull(user);
        Assert.Equal("U001", user.Code);
        Assert.Equal("Juan Perez", user.Name);
    }

    [Fact]
    public void RegisterUser_WithDuplicateCode_ShouldThrowException()
    {
        var library = new Library();
        library.RegisterUser("U001", "Juan Perez");

        var exception = Assert.Throws<InvalidOperationException>(
            () => library.RegisterUser("U001", "Maria Lopez"));

        Assert.Equal("Ya existe un usuario con el codigo U001", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void RegisterUser_WithEmptyName_ShouldThrowException(string? name)
    {
        var library = new Library();

        var exception = Assert.Throws<ArgumentException>(
            () => library.RegisterUser("U001", name!));

        Assert.Equal("El nombre del usuario no puede estar vacio", exception.Message);
    }
}