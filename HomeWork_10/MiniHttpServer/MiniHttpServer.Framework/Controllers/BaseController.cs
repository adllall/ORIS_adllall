using System.Net;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.Controllers;

public abstract class BaseController
{
    protected HttpListenerContext Context { get; private set; } = null!;
    protected IUserSessionService SessionService { get; private set; } = null!;

    public void Initialize(HttpListenerContext context, IUserSessionService sessionService)
    {
        Context = context;
        SessionService = sessionService;
    }

    protected IHttpResult Html(string html)
    {
        return new HtmlResult(html);
    }

    protected IHttpResult Json(object data)
    {
        return new JsonResult(data);
    }

    protected IHttpResult Page(string template, object model)
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "Templates",
            template);

        return new PageResult(path, model);
    }
}
