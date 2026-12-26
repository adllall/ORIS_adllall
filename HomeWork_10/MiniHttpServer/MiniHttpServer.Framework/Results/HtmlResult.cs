using System.Net;
using System.Text;

namespace MiniHttpServer.Framework.Results;

public class HtmlResult : IHttpResult
{
    private readonly string html;

    public string ContentType => "text/html; charset=utf-8";

    public HtmlResult(string html)
    {
        this.html = html;
    }

    public string GetContent()
    {
        return html;
    }

    public async Task ExecuteAsync(HttpListenerResponse response)
    {
        byte[] data = Encoding.UTF8.GetBytes(GetContent());

        response.StatusCode = 200;
        response.ContentType = ContentType;
        response.ContentLength64 = data.Length;

        await response.OutputStream.WriteAsync(data);
    }
}
