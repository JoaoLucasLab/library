public interface IBook
{
    string GetId();
    string GetName();
    Author GetAuthor();
    bool IsAvailable();
    void Rent();
    void Return();
    void DisplayData();
}