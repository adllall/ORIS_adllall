using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[Controller]
public class CookieController : BaseController
{
    private const string CookieName = "testCookie";

    [Get]
    public IHttpResult Set()
    {
        ResponseCookies.Write(Context.Response, new Cookie(CookieName, "HelloWorld", "/")
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddMinutes(30)
        });

        return Html("<h1>Cookie установлена</h1>");
    }

    [Get]
    public IHttpResult Get()
    {
        return Json(new { Value = Context.Request.Cookies[CookieName]?.Value });
    }

    [Get]
    public IHttpResult Delete()
    {
        ResponseCookies.Write(Context.Response, new Cookie(CookieName, string.Empty, "/")
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddDays(-1)
        });

        return Html("<h1>Cookie удалена</h1>");
    }
}
