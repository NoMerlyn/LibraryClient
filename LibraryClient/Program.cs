using LibraryCore;

var library = new Library();
SeedData(library);

bool running = true;
while (running)
{
    Console.WriteLine("\n══════════════════════════════════════");
    Console.WriteLine("     SISTEMA DE GESTIÓN DE BIBLIOTECA");
    Console.WriteLine("══════════════════════════════════════");
    Console.WriteLine("1. Registrar libro");
    Console.WriteLine("2. Registrar usuario");
    Console.WriteLine("3. Prestar libro"); 
    Console.WriteLine("4. Devolver libro");
    Console.WriteLine("5. Listar libros disponibles");
    Console.WriteLine("6. Listar libros prestados");
    Console.WriteLine("7. Historial de usuario");
    Console.WriteLine("0. Salir");
    Console.Write("\nSeleccione una opción: ");

    var option = Console.ReadLine();
    Console.WriteLine();

    try
    {
        running = option switch
        {
            "1" => RegisterBook(library),
            "2" => RegisterUser(library),
            "3" => LoanBook(library),
            "4" => ReturnBook(library),
            "5" => ListAvailableBooks(library),
            "6" => ListLoanedBooks(library),
            "7" => ShowUserHistory(library),
            "0" => false,
            _ => ShowInvalidOption()
        };
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error: {ex.Message}");
    }
}

Console.WriteLine("¡Hasta pronto!");

static bool RegisterBook(Library library)
{
    Console.Write("Código: ");
    var code = Console.ReadLine() ?? "";
    Console.Write("Título: ");
    var title = Console.ReadLine() ?? "";
    Console.Write("Autor: ");
    var author = Console.ReadLine() ?? "";
    Console.Write("Ejemplares: ");
    var copies = int.Parse(Console.ReadLine() ?? "0");

    library.RegisterBook(code, title, author, copies);
    Console.WriteLine("✅ Libro registrado correctamente");
    return true;
}

static bool RegisterUser(Library library)
{
    Console.Write("Código: ");
    var code = Console.ReadLine() ?? "";
    Console.Write("Nombre: ");
    var name = Console.ReadLine() ?? "";

    library.RegisterUser(code, name);
    Console.WriteLine("✅ Usuario registrado correctamente");
    return true;
}

static bool LoanBook(Library library)
{
    Console.Write("Código del libro: ");
    var bookCode = Console.ReadLine() ?? "";
    Console.Write("Código del usuario: ");
    var userCode = Console.ReadLine() ?? "";

    library.LoanBook(bookCode, userCode);
    Console.WriteLine("✅ Préstamo realizado correctamente");
    return true;
}

static bool ReturnBook(Library library)
{
    Console.Write("Código del libro: ");
    var bookCode = Console.ReadLine() ?? "";
    Console.Write("Código del usuario: ");
    var userCode = Console.ReadLine() ?? "";

    library.ReturnBook(bookCode, userCode);
    Console.WriteLine("✅ Devolución realizada correctamente");
    return true;
}

static bool ListAvailableBooks(Library library)
{
    var books = library.GetAvailableBooks().ToList();
    
    if (books.Count == 0)
    {
        Console.WriteLine("No hay libros disponibles");
        return true;
    }

    Console.WriteLine("┌─────────┬────────────────────────────────┬────────────────────┬───────────┐");
    Console.WriteLine("│ Código  │ Título                         │ Autor              │ Disponib. │");
    Console.WriteLine("├─────────┼────────────────────────────────┼────────────────────┼───────────┤");
    
    foreach (var book in books)
    {
        Console.WriteLine($"│ {book.Code,-7} │ {Truncate(book.Title, 30),-30} │ {Truncate(book.Author, 18),-18} │ {book.AvailableCopies,9} │");
    }
    
    Console.WriteLine("└─────────┴────────────────────────────────┴────────────────────┴───────────┘");
    return true;
}

static bool ListLoanedBooks(Library library)
{
    var loans = library.GetLoanedBooks().ToList();
    
    if (loans.Count == 0)
    {
        Console.WriteLine("No hay libros prestados actualmente");
        return true;
    }

    Console.WriteLine("┌─────────┬────────────────────────────────┬─────────┬────────────────────┐");
    Console.WriteLine("│ Libro   │ Título                         │ Usuario │ Nombre             │");
    Console.WriteLine("├─────────┼────────────────────────────────┼─────────┼────────────────────┤");
    
    foreach (var loan in loans)
    {
        Console.WriteLine($"│ {loan.BookCode,-7} │ {Truncate(loan.BookTitle, 30),-30} │ {loan.UserCode,-7} │ {Truncate(loan.UserName, 18),-18} │");
    }
    
    Console.WriteLine("└─────────┴────────────────────────────────┴─────────┴────────────────────┘");
    return true;
}

static bool ShowUserHistory(Library library)
{
    Console.Write("Código del usuario: ");
    var userCode = Console.ReadLine() ?? "";
    
    var user = library.GetUser(userCode);
    if (user == null)
    {
        Console.WriteLine($"❌ No existe el usuario {userCode}");
        return true;
    }

    var history = library.GetUserLoanHistory(userCode).ToList();
    
    if (history.Count == 0)
    {
        Console.WriteLine($"El usuario {user.Name} no tiene préstamos registrados");
        return true;
    }

    Console.WriteLine($"\nHistorial de {user.Name}:");
    Console.WriteLine("┌─────────┬─────────────────────┬─────────────────────┬────────────┐");
    Console.WriteLine("│ Libro   │ Fecha Préstamo      │ Fecha Devolución    │ Estado     │");
    Console.WriteLine("├─────────┼─────────────────────┼─────────────────────┼────────────┤");
    
    foreach (var loan in history)
    {
        var returnDate = loan.ReturnDate?.ToString("dd/MM/yyyy HH:mm") ?? "-";
        var status = loan.IsReturned ? "Devuelto" : "Prestado";
        Console.WriteLine($"│ {loan.BookCode,-7} │ {loan.LoanDate:dd/MM/yyyy HH:mm} │ {returnDate,-19} │ {status,-10} │");
    }
    
    Console.WriteLine("└─────────┴─────────────────────┴─────────────────────┴────────────┘");
    return true;
}

static bool ShowInvalidOption()
{
    Console.WriteLine("❌ Opción no válida");
    return true;
}

static string Truncate(string value, int maxLength) =>
    value.Length <= maxLength ? value : value[..(maxLength - 3)] + "...";

static void SeedData(Library library)
{
    // Datos de ejemplo para pruebas
    library.RegisterBook("B001", "Clean Code", "Robert C. Martin", 3);
    library.RegisterBook("B002", "The Pragmatic Programmer", "David Thomas", 2);
    library.RegisterBook("B003", "Design Patterns", "Gang of Four", 1);
    
    library.RegisterUser("U001", "Juan Pérez");
    library.RegisterUser("U002", "María López");
}
