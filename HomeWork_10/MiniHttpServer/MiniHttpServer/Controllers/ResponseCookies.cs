using System.Net;

namespace MiniHttpServer.Controllers;

internal static class ResponseCookies
{
    public static void Write(HttpListenerResponse response, Cookie cookie)
    {
        // HttpListenerResponse.SetCookie on Windows omits HttpOnly from the header.
        string header = $"{cookie.Name}={cookie.Value}; Path={cookie.Path}; Expires={cookie.Expires.ToUniversalTime():R}";

        if (cookie.Expires <= DateTime.UtcNow)
            header += "; Max-Age=0";

        if (cookie.HttpOnly)
            header += "; HttpOnly";

        if (cookie.Secure)
            header += "; Secure";

        response.AppendHeader("Set-Cookie", header + "; SameSite=Lax");
    }
}
