using MiniHttpServer.Services.Authentication;

namespace MiniHttpServer.Framework.UnitTests.Authentication;

[TestClass]
public class UserSessionServiceTests
{
    [TestMethod]
    public void CreateSession_CreatesAnIdentifierForTheUser()
    {
        var sessions = new UserSessionService();

        string sessionId = sessions.CreateSession(42);

        Assert.IsTrue(Guid.TryParseExact(sessionId, "N", out _));
        Assert.AreEqual<int?>(42, sessions.GetUserId(sessionId));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("4ef876cc3d5c4f01b3bd662ae173bea4")]
    public void GetUserId_MissingOrUnknownIdentifier_ReturnsNull(string? sessionId)
    {
        var sessions = new UserSessionService();

        Assert.IsNull(sessions.GetUserId(sessionId));
    }

    [TestMethod]
    public void GetUserId_ReturnsNullAtExpiry()
    {
        var clock = new TestClock();
        var sessions = new UserSessionService(clock);
        string sessionId = sessions.CreateSession(42);

        clock.UtcNow += TimeSpan.FromMinutes(29);
        Assert.AreEqual<int?>(42, sessions.GetUserId(sessionId));

        clock.UtcNow += TimeSpan.FromMinutes(1);
        Assert.IsNull(sessions.GetUserId(sessionId));
    }

    [TestMethod]
    public void RemoveSession_InvalidatesOnlyTheSelectedSession()
    {
        var sessions = new UserSessionService();
        string closedSession = sessions.CreateSession(42);
        string openSession = sessions.CreateSession(75);

        sessions.RemoveSession(closedSession);
        sessions.RemoveSession(closedSession);

        Assert.IsNull(sessions.GetUserId(closedSession));
        Assert.AreEqual<int?>(75, sessions.GetUserId(openSession));
    }

    [TestMethod]
    public void CreateSession_MultipleSessionsHaveUniqueIdentifiers()
    {
        var sessions = new UserSessionService();
        var ids = Enumerable.Range(0, 40).Select(_ => sessions.CreateSession(42)).ToArray();

        Assert.AreEqual(ids.Length, ids.Distinct().Count());
    }

    private sealed class TestClock : TimeProvider
    {
        public DateTimeOffset UtcNow { get; set; } = DateTimeOffset.UnixEpoch;

        public override DateTimeOffset GetUtcNow() => UtcNow;
    }
}
