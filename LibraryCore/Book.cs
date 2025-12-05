namespace LibraryCore;

public class Book
{
    public string Code { get; }
    public string Title { get; }
    public string Author { get; }
    public int TotalCopies { get; }
    public int AvailableCopies { get; private set; }

    public Book(string code, string title, string author, int totalCopies)
    {
        Code = code;
        Title = title;
        Author = author;
        TotalCopies = totalCopies;
        AvailableCopies = totalCopies;
    }

    public void DecreaseCopies() => AvailableCopies--;
    public void IncreaseCopies() => AvailableCopies++;
}