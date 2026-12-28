namespace GameLibrary.Models;

public class ProPlayer : Player
{
    public string TeamName { get; }
    [System.Text.Json.Serialization.JsonIgnore]
    public override string PlayerType => "Pro";

    public ProPlayer(int id, string username, string? teamName = null,
                     IReadOnlyList<GameStat>? stats = null)
        : base(id, username, stats)
    {
        TeamName = string.IsNullOrWhiteSpace(teamName) ? "Independent" : teamName.Trim();
    }

    public override string Describe() => $"{base.Describe()}, team {TeamName}";
}