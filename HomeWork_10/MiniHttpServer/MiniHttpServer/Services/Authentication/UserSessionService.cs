using System.Collections.Concurrent;
using MiniHttpServer.Framework.Authentication;

namespace MiniHttpServer.Services.Authentication;

public sealed class UserSessionService : IUserSessionService
{
    internal static readonly TimeSpan SessionLifetime = TimeSpan.FromMinutes(30);

    private readonly ConcurrentDictionary<string, SessionInfo> sessions = new();
    private readonly TimeProvider clock;

    public UserSessionService(TimeProvider? clock = null)
    {
        this.clock = clock ?? TimeProvider.System;
    }

    public string CreateSession(int userId)
    {
        string sessionId = Guid.NewGuid().ToString("N");
        var session = new SessionInfo(userId, clock.GetUtcNow() + SessionLifetime);

        if (!sessions.TryAdd(sessionId, session))
            throw new InvalidOperationException("Не удалось создать уникальный сеанс.");

        return sessionId;
    }

    public int? GetUserId(string? sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId) || !sessions.TryGetValue(sessionId, out var session))
            return null;

        if (session.ExpiresAt <= clock.GetUtcNow())
        {
            sessions.TryRemove(sessionId, out _);
            return null;
        }

        return session.UserId;
    }

    public void RemoveSession(string? sessionId)
    {
        if (!string.IsNullOrWhiteSpace(sessionId))
            sessions.TryRemove(sessionId, out _);
    }

    private sealed record SessionInfo(int UserId, DateTimeOffset ExpiresAt);
}
