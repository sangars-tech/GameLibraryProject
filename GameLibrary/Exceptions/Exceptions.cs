namespace GameLibrary.Exceptions;

// Custom exceptions give the menu a clear reason for each failure.
public class PlayerNotFoundException : Exception
{
    public PlayerNotFoundException(int id) : base($"No player with ID {id}.") { }
}

public class DuplicatePlayerException : Exception
{
    public DuplicatePlayerException(string message) : base(message) { }
}

public class DataStoreException : Exception
{
    public bool CanContinue { get; }

    public DataStoreException(string message, Exception inner, bool canContinue = false)
        : base(message, inner) => CanContinue = canContinue;
}