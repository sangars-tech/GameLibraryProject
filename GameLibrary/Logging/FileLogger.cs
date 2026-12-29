using GameLibrary.Interfaces;

namespace GameLibrary.Logging;

// Singleton pattern: the whole program shares one logger and one log file.
public sealed class FileLogger : ILogger
{
    private static readonly Lazy<FileLogger> _instance = new(() => new FileLogger());
    public static FileLogger Instance => _instance.Value;

    private readonly string _path = Path.Combine(AppContext.BaseDirectory, "data", "log.txt");

    private FileLogger() { }

    public void Log(string message)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.AppendAllText(_path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A logging problem must not crash the program.
            Console.Error.WriteLine($"Warning: could not write log ({ex.Message})");
        }
    }
}