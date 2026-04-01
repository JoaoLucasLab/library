public class Library
{
    private List<IBook> _books;
    private string _street;
    private string _city;
    private string _state;

    public Library(List<IBook> books, string street, string city, string state)
    {
        _books = books ?? new List<IBook>();
        _street = street;
        _city = city;
        _state = state;
    }

    public void AddBook(IBook book)
    {
        _books.Add(book);
    }

    public void RemoveBook(IBook book)
    {
        _books.Remove(book);
    }

    public IBook FindBookById(string id)
    {
        return _books.FirstOrDefault(b => b.GetId() == id);
    }

    public void ListBooks()
    {
        Console.WriteLine("Available Books:");
        foreach (var book in _books.Where(b => b.IsAvailable()))
        {
            book.DisplayData();
            Console.WriteLine("---");
        }
    }

    public void displayAddress()
    {
        Console.WriteLine($"{_street}");
        Console.WriteLine($"{_city}");
        Console.WriteLine($"{_state}");
    }
}