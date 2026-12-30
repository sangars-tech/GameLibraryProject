using GameLibrary.Exceptions;
using GameLibrary.Interfaces;
using GameLibrary.Models;
using GameLibrary.Patterns;

namespace GameLibrary.Services;

public class PlayerManager
{
    private readonly IPlayerRepository _repository;
    private readonly ILogger _logger;
    // Generic collection: Dictionary prevents duplicate IDs and gives fast access.
    private readonly Dictionary<int, Player> _players = new();

    public IReadOnlyCollection<Player> Players => _players.Values;

    // Dependency injection: tests can pass in fake versions of these interfaces.
    public PlayerManager(IPlayerRepository repository, ILogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public void Load()
    {
        var loaded = _repository.Load();
        _players.Clear();
        foreach (var p in loaded) _players.Add(p.Id, p);
        _logger.Log($"Loaded {_players.Count} players.");
    }

    public Player AddPlayer(PlayerKind kind, int id, string username, string? team = null)
    {
        if (_players.ContainsKey(id))
            throw new DuplicatePlayerException($"ID {id} is already used.");
        EnsureUsernameFree(username, id);

        var player = PlayerFactory.Create(kind, id, username, team);
        _players.Add(id, player);
        Commit($"Added player {id} ({player.Username}).");
        return player;
    }

    public Player GetPlayer(int id) =>
        _players.TryGetValue(id, out var player) ? player : throw new PlayerNotFoundException(id);

    public void Rename(int id, string newUsername)
    {
        var player = GetPlayer(id);
        EnsureUsernameFree(newUsername, id);
        player.Rename(newUsername);
        Commit($"Renamed player {id} to {player.Username}.");
    }

    public void RecordSession(int id, string game, double hours, int score)
    {
        GetPlayer(id).RecordSession(game, hours, score);
        Commit($"Recorded session for player {id}: {game}, {hours} hrs, score {score}.");
    }

    // Used to correct a wrong entry (overwrites instead of adding).
    public void UpdateStat(int id, string game, double hours, int score)
    {
        var stat = GetPlayer(id).FindStat(game)
                   ?? throw new ArgumentException($"This player has no record for {game}.");
        stat.Set(hours, score);
        Commit($"Corrected stats for player {id}: {stat.GameName}.");
    }

    private void EnsureUsernameFree(string username, int ownerId)
    {
        if (_players.Values.Any(p => p.Id != ownerId &&
            p.Username.Equals(username?.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new DuplicatePlayerException($"Username '{username}' is already taken.");
    }

    private void Commit(string message)
    {
        _repository.Save(_players.Values);
        _logger.Log(message);
    }
}