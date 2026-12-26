using System.Net;
using System.Net.Sockets;
using DotAndGame.Shared;

namespace DotAndGame.Server;

public class TcpGameServer
{
    private readonly TcpListener listener = new(IPAddress.Loopback, 8888);
    private readonly GameState state = new();
    private readonly Dictionary<ClientHandler, Player> clients = new();
    private readonly object sync = new();

    public async Task ListenAsync(CancellationToken token)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
        listener.Start();
        Console.WriteLine("Сервер запущен: 127.0.0.1:8888");
        var tasks = new List<Task>();

        try
        {
            while (!stop.IsCancellationRequested)
            {
                TcpClient socket = await listener.AcceptTcpClientAsync(stop.Token);
                var handler = new ClientHandler(socket, this);
                tasks.RemoveAll(t => t.IsCompleted);
                tasks.Add(handler.RunAsync(stop.Token));
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        finally
        {
            stop.Cancel();
            listener.Stop();
            await Task.WhenAll(tasks);
        }
    }

    public bool Join(ClientHandler client, string name)
    {
        lock (sync)
        {
            var player = state.AddPlayer(name);
            if (player == null)
                return false;

            clients.Add(client, player);
            client.Enqueue(new GameMessage
            {
                Type = "GameState",
                PlayerId = player.Id,
                Players = state.GetPlayers(),
                Points = state.GetPoints()
            });

            Broadcast(new GameMessage
            {
                Type = "Players",
                Players = state.GetPlayers()
            });

            Console.WriteLine($"{player.Name} подключился");
            return true;
        }
    }

    public void PlacePoint(ClientHandler client, float x, float y)
    {
        lock (sync)
        {
            if (!clients.TryGetValue(client, out var player))
                return;

            var point = state.AddPoint(player.Id, x, y);
            if (point == null)
                return;

            Broadcast(new GameMessage
            {
                Type = "PointAdded",
                X = point.X,
                Y = point.Y,
                PlayerId = point.PlayerId,
                Color = point.Color
            });
        }
    }

    public void Leave(ClientHandler client)
    {
        lock (sync)
        {
            if (!clients.Remove(client, out var player))
                return;

            state.RemovePlayer(player.Id);
            Broadcast(new GameMessage
            {
                Type = "Players",
                Players = state.GetPlayers()
            });
            Console.WriteLine($"{player.Name} отключился");
        }
    }

    // Под блокировкой только добавляем сообщения в очереди.
    private void Broadcast(GameMessage message)
    {
        foreach (var client in clients.Keys)
            client.Enqueue(message);
    }
}
