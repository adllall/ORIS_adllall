using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Services.Authentication;

namespace MiniHttpServer.Controllers;

[Controller]
public class AuthController : BaseController
{
    [Post]
    public IHttpResult Login(string login, string password)
    {
        const string testLogin = "student";
        const string testPassword = "test123";
        const int testUserId = 1;

        Context.Response.Headers[HttpResponseHeader.CacheControl] = "no-store";

        if (login != testLogin || password != testPassword)
        {
            return new JsonResult(new { Success = false, Message = "Неверный логин или пароль" },
                (int)HttpStatusCode.Unauthorized);
        }

        string? previousSessionId = Context.Request.Cookies[IUserSessionService.CookieName]?.Value;
        string sessionId = SessionService.CreateSession(testUserId);
        SessionService.RemoveSession(previousSessionId);

        SetSessionCookie(sessionId, DateTime.UtcNow.Add(UserSessionService.SessionLifetime));
        return Json(new { Success = true, Message = "Вход выполнен" });
    }

    [Post]
    public IHttpResult Logout()
    {
        string? sessionId = Context.Request.Cookies[IUserSessionService.CookieName]?.Value;
        SessionService.RemoveSession(sessionId);

        Context.Response.Headers[HttpResponseHeader.CacheControl] = "no-store";
        SetSessionCookie(string.Empty, DateTime.UtcNow.AddDays(-1));
        return Json(new { Success = true, Message = "Выход выполнен" });
    }

    private void SetSessionCookie(string value, DateTime expires)
    {
        ResponseCookies.Write(Context.Response, new Cookie(IUserSessionService.CookieName, value, "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = expires
        });
    }
}
