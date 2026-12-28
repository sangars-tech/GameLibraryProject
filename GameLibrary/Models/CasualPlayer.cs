namespace GameLibrary.Models;

public class CasualPlayer : Player
{
    [System.Text.Json.Serialization.JsonIgnore]
    public override string PlayerType => "Casual";

    public CasualPlayer(int id, string username, IReadOnlyList<GameStat>? stats = null)
        : base(id, username, stats) { }
}