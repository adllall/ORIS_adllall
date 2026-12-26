using System.Net;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.Results;

public class PageResult : IHttpResult
{
    private readonly string path;
    private readonly object model;
    private readonly IHtmlTemplateRenderer renderer;

    public PageResult(string path, object model,
        IHtmlTemplateRenderer? renderer = null)
    {
        this.path = path;
        this.model = model;
        this.renderer = renderer ?? new HtmlTemplateRenderer();
    }

    public string GetContent()
    {
        return renderer.RenderFromFile(path, model);
    }

    public async Task ExecuteAsync(HttpListenerResponse response)
    {
        await new HtmlResult(GetContent()).ExecuteAsync(response);
    }
}
