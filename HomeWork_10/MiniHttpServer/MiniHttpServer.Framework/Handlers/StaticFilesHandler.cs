using System.Net;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Content;
using MiniHttpServer.Framework.Handler;

namespace MiniHttpServer.Framework.Handler;

public class StaticFilesHandler : RequestHandler
{
    private readonly string staticFolder;

    public StaticFilesHandler(ServerSettings settings)
    {
        staticFolder = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            settings.PublicDirectoryPath));
    }

    public override async Task HandleAsync(HttpListenerContext context)
    {
        if (context.Request.HttpMethod != "GET")
        {
            await HandleNextAsync(context);
            return;
        }

        string path = Uri.UnescapeDataString(
            context.Request.Url?.AbsolutePath ?? "/").TrimStart('/');

        if (path == "")
            path = "index.html";

        string filePath = Path.GetFullPath(
            Path.Combine(staticFolder, path));

        string prefix = Path.TrimEndingDirectorySeparator(staticFolder)
                        + Path.DirectorySeparatorChar;

        if (!filePath.StartsWith(prefix, OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)
            || !File.Exists(filePath))
        {
            await HandleNextAsync(context);
            return;
        }

        context.Response.StatusCode = 200;
        context.Response.ContentType = MimeTypeProvider.GetMimeType(filePath);

        using var file = File.OpenRead(filePath);

        context.Response.ContentLength64 = file.Length;

        await file.CopyToAsync(context.Response.OutputStream);
    }
}
