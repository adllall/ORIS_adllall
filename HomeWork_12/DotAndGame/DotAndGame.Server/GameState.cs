using DotAndGame.Shared;

namespace DotAndGame.Server;

public class GameState
{
    private readonly string[] palette =
    [
        "#E74C3C", "#3498DB", "#2ECC71",
        "#9B59B6", "#F39C12", "#1ABC9C"
    ];

    private readonly List<Player> players = new();
    private readonly List<GamePoint> points = new();

    public List<Player> GetPlayers() => players.ToList();
    public List<GamePoint> GetPoints() => points.ToList();

    public Player? AddPlayer(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        string? color = palette.FirstOrDefault(c =>
            players.All(p => p.Color != c));

        if (color == null)
            return null;

        var player = new Player
        {
            Id = Guid.NewGuid().ToString(),
            Name = name.Trim(),
            Color = color
        };

        players.Add(player);
        return player;
    }

    public GamePoint? AddPoint(string playerId, float x, float y)
    {
        if (!float.IsFinite(x) || !float.IsFinite(y) ||
            x < 0 || x > 1 || y < 0 || y > 1)
            return null;

        var player = players.FirstOrDefault(p => p.Id == playerId);
        if (player == null)
            return null;

        var point = new GamePoint
        {
            X = x,
            Y = y,
            PlayerId = player.Id,
            Color = player.Color
        };

        points.Add(point);
        return point;
    }

    public void RemovePlayer(string playerId)
    {
        players.RemoveAll(p => p.Id == playerId);
        if (players.Count == 0)
            points.Clear();
    }
}
