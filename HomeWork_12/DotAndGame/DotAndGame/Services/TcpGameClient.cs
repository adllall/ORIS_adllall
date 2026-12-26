using System.Net.Sockets;
using System.Text.Json;
using DotAndGame.Shared;

namespace DotAndGame.Services;

public sealed class TcpGameClient : IDisposable
{
    private TcpClient? socket;
    private StreamWriter? writer;
    private readonly SemaphoreSlim sendLock = new(1, 1);
    private int closed;

    public event Action<GameMessage>? MessageReceived;
    public event Action<string>? Disconnected;

    public async Task ConnectAsync(string host, int port, string name)
    {
        if (socket != null || Volatile.Read(ref closed) != 0)
            throw new InvalidOperationException("Клиент уже использован.");

        var connection = new TcpClient();
        socket = connection;
        StreamReader? reader = null;

        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            await connection.ConnectAsync(host, port, timeout.Token).ConfigureAwait(false);
            var stream = connection.GetStream();
            reader = new StreamReader(stream, leaveOpen: true);
            writer = new StreamWriter(stream, leaveOpen: true)
            {
                AutoFlush = true,
                NewLine = "\n"
            };

            await SendAsync(new GameMessage { Type = "Join", Name = name })
                .ConfigureAwait(false);

            string? line = await reader.ReadLineAsync(timeout.Token).ConfigureAwait(false);
            if (line == null)
                throw new IOException("Сервер закрыл соединение.");

            var message = JsonSerializer.Deserialize<GameMessage>(line);
            if (message?.Type == "Error")
                throw new InvalidOperationException(message.Error ?? "Вход отклонён.");
            if (message?.Type != "GameState")
                throw new IOException("Сервер не прислал состояние игры.");

            MessageReceived?.Invoke(message);
            _ = ReceiveAsync(reader);
        }
        catch (OperationCanceledException)
        {
            reader?.Dispose();
            Dispose();
            throw new IOException("Сервер не ответил вовремя.");
        }
        catch
        {
            reader?.Dispose();
            Dispose();
            throw;
        }
    }

    public Task SendPointAsync(float x, float y)
    {
        return SendAsync(new GameMessage { Type = "PlacePoint", X = x, Y = y });
    }

    private async Task SendAsync(GameMessage message)
    {
        await sendLock.WaitAsync().ConfigureAwait(false);
        try
        {
            var output = writer;
            if (output == null || Volatile.Read(ref closed) != 0)
                throw new InvalidOperationException("Нет подключения к серверу.");

            await output.WriteLineAsync(JsonSerializer.Serialize(message)).ConfigureAwait(false);
        }
        finally
        {
            sendLock.Release();
        }
    }

    private async Task ReceiveAsync(StreamReader reader)
    {
        string status = "Соединение с сервером закрыто.";
        try
        {
            while (Volatile.Read(ref closed) == 0)
            {
                string? line = await reader.ReadLineAsync().ConfigureAwait(false);
                if (line == null)
                    break;

                var message = JsonSerializer.Deserialize<GameMessage>(line);
                if (message != null)
                    MessageReceived?.Invoke(message);
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or
                                   ObjectDisposedException or JsonException)
        {
            status = "Соединение с сервером прервано.";
        }
        finally
        {
            bool notify = Volatile.Read(ref closed) == 0;
            Dispose();
            reader.Dispose();
            if (notify)
                Disconnected?.Invoke(status);
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref closed, 1) != 0)
            return;

        socket?.Dispose();
        socket = null;
        writer = null;
    }
}
