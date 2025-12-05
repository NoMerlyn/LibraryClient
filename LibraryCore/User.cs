namespace LibraryCore;

public class User
{
    public string Code { get; }
    public string Name { get; }

    public User(string code, string name)
    {
        Code = code;
        Name = name;
    }
}