using GameLibrary.Models;

namespace GameLibrary.Patterns;

public enum PlayerKind { Casual, Pro }

// Factory pattern: the only place that decides which Player subclass to create.
public static class PlayerFactory
{
    public static Player Create(PlayerKind kind, int id, string username, string? teamName = null) =>
        kind switch
        {
            PlayerKind.Casual => new CasualPlayer(id, username),
            PlayerKind.Pro => new ProPlayer(id, username, teamName),
            _ => throw new ArgumentException("Unknown player type.")
        };
}