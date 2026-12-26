using System.Net;
using System.Text;
using System.Text.Json;

namespace MiniHttpServer.Framework.Results;

public class JsonResult : IHttpResult
{
    private readonly object data;

    public string ContentType => "application/json; charset=utf-8";
    public int StatusCode { get; }

    public JsonResult(object data, int statusCode = (int)HttpStatusCode.OK)
    {
        this.data = data;
        StatusCode = statusCode;
    }

    public string GetContent()
    {
        return JsonSerializer.Serialize(data);
    }

    public async Task ExecuteAsync(HttpListenerResponse response)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(GetContent());

        response.StatusCode = StatusCode;
        response.ContentType = ContentType;
        response.ContentLength64 = bytes.Length;

        await response.OutputStream.WriteAsync(bytes);
    }
}
