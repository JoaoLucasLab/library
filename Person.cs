public abstract class Person
{
    protected string _name;
    protected string _email;

    public Person(string name, string email)
    {
        _name = name;
        _email = email;
    }

    public string GetName() => _name;
    public string GetEmail() => _email;

    public abstract void DisplayInfo();
}