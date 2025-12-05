using System.Text.RegularExpressions;

namespace LibraryCore;

public partial class Library
{
    private readonly List<Book> _books = [];
    private readonly List<User> _users = [];
    private readonly List<Loan> _loans = [];

    [GeneratedRegex("^[a-zA-Z0-9]+$")]
    private static partial Regex AlphanumericRegex();

    private static bool IsValidCode(string code) => 
        !string.IsNullOrWhiteSpace(code) && AlphanumericRegex().IsMatch(code);

    public Book RegisterBook(string code, string title, string author, int copies)
    {
        if (!IsValidCode(code))
            throw new ArgumentException("El codigo solo puede contener letras y numeros");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("El titulo no puede estar vacio");

        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("El autor no puede estar vacio");

        if (copies <= 0)
            throw new ArgumentException("La cantidad de ejemplares debe ser mayor a 0");

        if (_books.Any(b => b.Code == code))
            throw new InvalidOperationException($"Ya existe un libro con el codigo {code}");

        var book = new Book(code, title, author, copies);
        _books.Add(book);
        return book;
    }

    public User RegisterUser(string code, string name)
    {
        if (!IsValidCode(code))
            throw new ArgumentException("El codigo solo puede contener letras y numeros");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del usuario no puede estar vacio");

        if (_users.Any(u => u.Code == code))
            throw new InvalidOperationException($"Ya existe un usuario con el codigo {code}");

        var user = new User(code, name);
        _users.Add(user);
        return user;
    }

    public Book? GetBook(string code) => _books.FirstOrDefault(b => b.Code == code);

    public User? GetUser(string code) => _users.FirstOrDefault(u => u.Code == code);

    public Loan LoanBook(string bookCode, string userCode)
    {
        var book = GetBook(bookCode)
            ?? throw new InvalidOperationException($"No existe el libro con codigo {bookCode}");

        _ = GetUser(userCode)
            ?? throw new InvalidOperationException($"No existe el usuario con codigo {userCode}");

        if (book.AvailableCopies <= 0)
            throw new InvalidOperationException($"No hay ejemplares disponibles del libro {bookCode}");

        var loan = new Loan(bookCode, userCode);
        _loans.Add(loan);
        book.DecreaseCopies();

        return loan;
    }

    public Loan ReturnBook(string bookCode, string userCode)
    {
        var loan = _loans.FirstOrDefault(l =>
            l.BookCode == bookCode &&
            l.UserCode == userCode &&
            !l.IsReturned)
            ?? throw new InvalidOperationException(
                $"No existe un prestamo activo de {bookCode} para el usuario {userCode}");

        var book = GetBook(bookCode)!;
        loan.MarkAsReturned();
        book.IncreaseCopies();

        return loan;
    }

    public IEnumerable<Book> GetAvailableBooks() =>
        _books.Where(b => b.AvailableCopies > 0);

    public IEnumerable<Book> GetAllBooks() => _books;

    public IEnumerable<User> GetAllUsers() => _users;

    public IEnumerable<LoanedBookInfo> GetLoanedBooks()
    {
        return _loans
            .Where(l => !l.IsReturned)
            .Select(l => new LoanedBookInfo(
                l.BookCode,
                GetBook(l.BookCode)!.Title,
                l.UserCode,
                GetUser(l.UserCode)!.Name));
    }

    public IEnumerable<Loan> GetUserLoanHistory(string userCode) =>
        _loans.Where(l => l.UserCode == userCode);
}