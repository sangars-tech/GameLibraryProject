namespace GameLibrary.Models;

// Abstract base class: holds identity shared by every kind of person in the system.
public abstract class Person
{
    public int Id { get; }
    public string Username { get; private set; } = "";

    protected Person(int id, string username)
    {
        if (id <= 0) throw new ArgumentException("ID must be a positive number.");
        Id = id;
        Rename(username);
    }

    public void Rename(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required.");
        Username = username.Trim();
    }
}