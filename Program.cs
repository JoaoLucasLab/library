public class Program
{
    public static void Main(string[] args)
    {
        // Create authors
        Author author1 = new Author("James Smith");
        Author author2 = new Author("Sther Khon");

        // Create books
        IBook book1 = new Book("1", "Bible", author1);
        IBook book2 = new Book("2", "Opera", author2);
        IBook ebook1 = new EBook("3", "Digital Bible", author1, "PDF");

        List<IBook> books = new List<IBook> { book1, book2, ebook1 };

        // Create library
        Library library = new Library(books, "264 N W", "Rexburg", "Idaho");

        // Create a user
        User user = new User("John Doe", "john@example.com", "password123");

        Console.WriteLine("Welcome to Our Library");
        bool running = true;
        while (running)
        {
            Console.WriteLine("\nChoose one option: ");
            Console.WriteLine("\t1. Rent a book");
            Console.WriteLine("\t2. List all available books");
            Console.WriteLine("\t3. Return a book");
            Console.WriteLine("\t4. View my rented books");
            Console.WriteLine("\t5. Exit");
            Console.Write("Enter your choice: ");

            if (int.TryParse(Console.ReadLine(), out int answer))
            {
                switch (answer)
                {
                    case 1:
                        Console.Write("Enter book ID to rent: ");
                        string rentId = Console.ReadLine();
                        IBook bookToRent = library.FindBookById(rentId);
                        if (bookToRent != null)
                        {
                            user.RentBook(bookToRent);
                        }
                        else
                        {
                            Console.WriteLine("Book not found.");
                        }
                        break;
                    case 2:
                        library.ListBooks();
                        break;
                    case 3:
                        Console.Write("Enter book ID to return: ");
                        string returnId = Console.ReadLine();
                        IBook bookToReturn = user.GetRentedBooks().FirstOrDefault(b => b.GetId() == returnId);
                        if (bookToReturn != null)
                        {
                            user.ReturnBook(bookToReturn);
                        }
                        else
                        {
                            Console.WriteLine("You haven't rented this book.");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Your rented books:");
                        foreach (var book in user.GetRentedBooks())
                        {
                            book.DisplayData();
                            Console.WriteLine("---");
                        }
                        break;
                    case 5:
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Please enter a valid number.");
            }
        }
    }
}