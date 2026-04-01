public class Author : Person
{
    public Author(string name, string email = "") : base(name, email) { }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Author: {_name}");
    }
}