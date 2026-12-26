using System.Net.Sockets;
using DotAndGame.Server;

Console.OutputEncoding = System.Text.Encoding.UTF8;
using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cancellation.Cancel();
};

try
{
    await new TcpGameServer().ListenAsync(cancellation.Token);
}
catch (SocketException ex)
{
    Console.WriteLine($"Ошибка сервера: {ex.Message}");
}
