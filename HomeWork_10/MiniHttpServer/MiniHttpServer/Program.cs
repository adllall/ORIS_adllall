using MiniHttpServer.Controllers;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Handler;
using MiniHttpServer.Services.Authentication;
using MiniHttpServer.Services;
using MiniHttpServer.Framework;

ServerSettings settings = ConfigurationManager.Instance.Settings;
if (args.Contains("--test-orm"))
{
    string connectionString = Environment.GetEnvironmentVariable("MINI_HTTP_SERVER_CONNECTION_STRING")
        ?? settings.ConnectionString;
    await OrmDemo.RunAsync(connectionString);
    return;
}

IUserSessionService sessions = new UserSessionService();

var controllers = new ControllersHandler(sessions, controllerAssembly: typeof(AuthController).Assembly);
var staticFiles = new StaticFilesHandler(settings);
controllers.SetNext(staticFiles);
staticFiles.SetNext(new NotFoundHandler());

var server = new HttpServer(settings, controllers);
server.Start();
Console.WriteLine($"http://127.0.0.1:{settings.Port}/login.html");

while (Console.ReadLine() is string command)
{
    if (command.Trim().Equals("stop", StringComparison.OrdinalIgnoreCase))
        break;
}

server.Stop();
