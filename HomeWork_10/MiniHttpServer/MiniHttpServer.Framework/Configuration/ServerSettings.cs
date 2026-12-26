namespace MiniHttpServer.Framework.Configuration;

public class ServerSettings
{
    public int Port { get; set; } = 8896;
    public string Path { get; set; } = "";
    public string PublicDirectoryPath { get; set; } = "static";
    public string ConnectionString { get; set; } = "";
}
