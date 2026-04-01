public class EBook : IBook
{
    private string _id;
    private string _name;
    private Author _author;
    private bool _isAvailable;
    private string _format; // e.g., PDF, EPUB

    public EBook(string id, string name, Author author, string format)
    {
        _id = id;
        _name = name;
        _author = author;
        _isAvailable = true;
        _format = format;
    }

    public string GetId() => _id;
    public string GetName() => _name;
    public Author GetAuthor() => _author;
    public bool IsAvailable() => _isAvailable;
    public string GetFormat() => _format;

    public void Rent() { _isAvailable = false; }
    public void Return() { _isAvailable = true; }

    public void DisplayData()
    {
        Console.WriteLine($"ID: {_id}");
        Console.WriteLine($"Author: {_author.GetName()}");
        Console.WriteLine($"Name: {_name}");
        Console.WriteLine($"Format: {_format}");
        Console.WriteLine($"Available: {_isAvailable}");
    }
}