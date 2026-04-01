public class Book : IBook
{
    private string _id;
    private string _name;
    private Author _author;
    private bool _isAvailable;

    public Book(string id, string name, Author author)
    {
        _id = id;
        _name = name;
        _author = author;
        _isAvailable = true;
    }

    public string GetId() => _id;
    public string GetName() => _name;
    public Author GetAuthor() => _author;
    public bool IsAvailable() => _isAvailable;

    public void Rent() { _isAvailable = false; }
    public void Return() { _isAvailable = true; }

    public void DisplayData()
    {
        Console.WriteLine($"ID: {_id}");
        Console.WriteLine($"Author: {_author.GetName()}");
        Console.WriteLine($"Name: {_name}");
        Console.WriteLine($"Available: {_isAvailable}");
    }
}