using GameLibrary.Data;
using GameLibrary.Exceptions;
using GameLibrary.Logging;
using GameLibrary.Services;
using GameLibrary.UI;

// Program.cs only creates the objects and starts the menu.
var logger = FileLogger.Instance;
var repository = new JsonPlayerRepository(Path.Combine(AppContext.BaseDirectory, "data", "players.json"));
var manager = new PlayerManager(repository, logger);

try
{
    manager.Load();
}
catch (DataStoreException ex)
{
    Console.WriteLine(ex.Message);
    logger.Log($"ERROR: {ex.Message}");
    if (!ex.CanContinue) return; // stop rather than risk overwriting data
}

try
{
    new ConsoleMenu(manager, logger).Run();
}
catch (EndOfStreamException)
{
    Console.WriteLine("\nInput closed.");
}
logger.Log("Application closed.");