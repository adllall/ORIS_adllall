using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Channels;
using DotAndGame.Shared;

namespace DotAndGame.Server;

public class ClientHandler
{
    private readonly TcpClient socket;
    private readonly TcpGameServer server;
    private readonly Channel<GameMessage> outgoing =
        Channel.CreateUnbounded<GameMessage>(new UnboundedChannelOptions
        {
            SingleReader = true
        });

    public ClientHandler(TcpClient socket, TcpGameServer server)
    {
        this.socket = socket;
        this.server = server;
    }

    public void Enqueue(GameMessage message)
    {
        outgoing.Writer.TryWrite(message);
    }

    public async Task RunAsync(CancellationToken token)
    {
        Task sendTask = Task.CompletedTask;
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
        using var registration = stop.Token.Register(() => socket.Dispose());

        try
        {
            var stream = socket.GetStream();
            using var reader = new StreamReader(stream, leaveOpen: true);
            var writer = new StreamWriter(stream, leaveOpen: true)
            {
                AutoFlush = true,
                NewLine = "\n"
            };

            var first = await reader.ReadLineAsync(stop.Token);
            if (first == null)
                return;

            var join = JsonSerializer.Deserialize<GameMessage>(first);
            if (join?.Type != "Join" || string.IsNullOrWhiteSpace(join.Name) ||
                join.Name.Length > 50)
            {
                await SendErrorAsync(writer, "Введите корректное имя.");
                return;
            }

            if (!server.Join(this, join.Name))
            {
                await SendErrorAsync(writer, "Все 6 игровых мест заняты.");
                return;
            }

            sendTask = SendLoopAsync(writer, stop);
            while (!stop.IsCancellationRequested)
            {
                string? line = await reader.ReadLineAsync(stop.Token);
                if (line == null)
                    break;

                GameMessage? message;
                try
                {
                    message = JsonSerializer.Deserialize<GameMessage>(line);
                }
                catch (JsonException)
                {
                    continue;
                }

                if (message?.Type == "PlacePoint")
                    server.PlacePoint(this, message.X, message.Y);
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or
                                   ObjectDisposedException or OperationCanceledException or JsonException)
        {
        }
        finally
        {
            server.Leave(this);
            outgoing.Writer.TryComplete();
            stop.Cancel();
            socket.Dispose();
            await sendTask;
        }
    }

    private async Task SendLoopAsync(StreamWriter writer, CancellationTokenSource stop)
    {
        try
        {
            await foreach (var message in outgoing.Reader.ReadAllAsync(stop.Token))
            {
                string json = JsonSerializer.Serialize(message);
                await writer.WriteLineAsync(json.AsMemory(), stop.Token);
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or
                                   ObjectDisposedException or OperationCanceledException)
        {
            stop.Cancel();
        }
    }

    private static Task SendErrorAsync(StreamWriter writer, string error)
    {
        return writer.WriteLineAsync(JsonSerializer.Serialize(new GameMessage
        {
            Type = "Error",
            Error = error
        }));
    }
}
