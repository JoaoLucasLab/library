public class User : Person
{
    private Guid _id;
    private string _password;
    private List<IBook> _rentedBooks;

    public User(string name, string email, string password) : base(name, email)
    {
        _id = Guid.NewGuid();
        _password = password;
        _rentedBooks = new List<IBook>();
    }

    public Guid GetId() => _id;
    public List<IBook> GetRentedBooks() => _rentedBooks;

    public override void DisplayInfo()
    {
        Console.WriteLine($"User: {_name}, Email: {_email}");
    }

    public void RentBook(IBook book)
    {
        if (book.IsAvailable())
        {
            book.Rent();
            _rentedBooks.Add(book);
            Console.WriteLine($"Book '{book.GetName()}' rented successfully.");
        }
        else
        {
            Console.WriteLine("Book is not available.");
        }
    }

    public void ReturnBook(IBook book)
    {
        if (_rentedBooks.Contains(book))
        {
            book.Return();
            _rentedBooks.Remove(book);
            Console.WriteLine($"Book '{book.GetName()}' returned successfully.");
        }
        else
        {
            Console.WriteLine("You haven't rented this book.");
        }
    }
}