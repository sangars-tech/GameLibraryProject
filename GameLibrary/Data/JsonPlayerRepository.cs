using System.Text.Json;
using GameLibrary.Exceptions;
using GameLibrary.Interfaces;
using GameLibrary.Models;

namespace GameLibrary.Data;

// Repository pattern: all file and JSON code is kept in this one class.
public class JsonPlayerRepository : IPlayerRepository
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly string _path;

    public JsonPlayerRepository(string path) => _path = Path.GetFullPath(path);

    public List<Player> Load()
    {
        // Missing file is normal on the first run.
        if (!File.Exists(_path)) return new List<Player>();

        try
        {
            var players = JsonSerializer.Deserialize<List<Player>>(File.ReadAllText(_path), Options)
                          ?? throw new JsonException("File contains no player list.");

            if (players.Any(p => p is null) || players.Select(p => p.Id).Distinct().Count() != players.Count)
                throw new JsonException("Empty or duplicate player records.");
            return players;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or ArgumentException)
        {
            // Malformed data: keep a copy before anything can overwrite it.
            string backup = $"{_path}.{DateTime.Now:yyyyMMdd-HHmmss-fff}.bak";
            try { File.Copy(_path, backup); }
            catch (Exception copyError) when (copyError is IOException or UnauthorizedAccessException)
            {
                throw new DataStoreException("Data file is damaged and could not be backed up.", copyError);
            }
            throw new DataStoreException($"Data file is damaged. A backup was saved to {backup}", ex, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataStoreException("Data file could not be read.", ex);
        }
    }

    public void Save(IEnumerable<Player> players)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            // Write a temporary file first, so a crash cannot leave a half-written data file.
            string temp = _path + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(players.ToList(), Options));
            File.Move(temp, _path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataStoreException("Could not save the data file.", ex);
        }
    }
}