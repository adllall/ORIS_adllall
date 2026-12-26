namespace MiniHttpServer.Framework.Authentication;

public interface IUserSessionService
{
    const string CookieName = "sessionId";

    string CreateSession(int userId);
    int? GetUserId(string? sessionId);
    void RemoveSession(string? sessionId);
}
