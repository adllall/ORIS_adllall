using DotAndGame.Server;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DotAndGame.Server.UnitTests;

[TestClass]
public class GameStateTests
{
    [TestMethod]
    public void FirstPlayerGetsColor()
    {
        var state = new GameState();
        var player = state.AddPlayer("Alex")!;
        Assert.AreEqual("#E74C3C", player.Color);
    }

    [TestMethod]
    public void TwoPlayersHaveDifferentColors()
    {
        var state = new GameState();
        var alex = state.AddPlayer("Alex")!;
        var maria = state.AddPlayer("Maria")!;
        Assert.AreNotEqual(alex.Color, maria.Color);
        Assert.AreNotEqual(alex.Id, maria.Id);
    }

    [TestMethod]
    public void PointKeepsPlayerColor()
    {
        var state = new GameState();
        var player = state.AddPlayer("Alex")!;
        var first = state.AddPoint(player.Id, 0.2f, 0.3f)!;
        var second = state.AddPoint(player.Id, 0.6f, 0.7f)!;
        Assert.AreEqual(player.Color, first.Color);
        Assert.AreEqual(first.Color, second.Color);
    }

    [TestMethod]
    public void PointBelongsToItsPlayer()
    {
        var state = new GameState();
        var alex = state.AddPlayer("Alex")!;
        var maria = state.AddPlayer("Maria")!;
        var point = state.AddPoint(maria.Id, 0.4f, 0.5f)!;
        Assert.AreEqual(maria.Id, point.PlayerId);
        Assert.AreNotEqual(alex.Id, point.PlayerId);
        Assert.AreEqual(0.4f, point.X);
        Assert.AreEqual(0.5f, point.Y);
    }

    [TestMethod]
    public void LeavingPlayerPointsRemain()
    {
        var state = new GameState();
        var alex = state.AddPlayer("Alex")!;
        state.AddPlayer("Maria");
        state.AddPoint(alex.Id, 0.1f, 0.2f);
        state.RemovePlayer(alex.Id);
        Assert.AreEqual(1, state.GetPlayers().Count);
        Assert.AreEqual(1, state.GetPoints().Count);
        Assert.AreEqual(alex.Id, state.GetPoints()[0].PlayerId);
        Assert.AreEqual(alex.Color, state.GetPoints()[0].Color);
    }

    [TestMethod]
    public void PointsRemainWhileAnotherPlayerIsConnected()
    {
        var state = new GameState();
        var alex = state.AddPlayer("Alex")!;
        var maria = state.AddPlayer("Maria")!;
        state.AddPoint(alex.Id, 0.2f, 0.3f);
        state.AddPoint(maria.Id, 0.4f, 0.5f);
        state.RemovePlayer(alex.Id);
        state.AddPlayer("Ivan");
        Assert.AreEqual(2, state.GetPoints().Count);
        Assert.AreEqual(alex.Color, state.GetPoints()[0].Color);
        Assert.AreEqual(maria.Color, state.GetPoints()[1].Color);
    }

    [TestMethod]
    public void LastPlayerLeavingClearsPoints()
    {
        var state = new GameState();
        var player = state.AddPlayer("Alex")!;
        state.AddPoint(player.Id, 0.3f, 0.4f);
        state.RemovePlayer(player.Id);
        Assert.AreEqual(0, state.GetPlayers().Count);
        Assert.AreEqual(0, state.GetPoints().Count);
    }

    [TestMethod]
    public void NewSessionStartsEmpty()
    {
        var state = new GameState();
        var alex = state.AddPlayer("Alex")!;
        var maria = state.AddPlayer("Maria")!;
        state.AddPoint(alex.Id, 0.5f, 0.5f);
        state.RemovePlayer(alex.Id);
        state.RemovePlayer(maria.Id);
        var ivan = state.AddPlayer("Ivan")!;
        Assert.AreEqual(0, state.GetPoints().Count);
        Assert.AreEqual(1, state.GetPlayers().Count);
        Assert.AreEqual("#E74C3C", ivan.Color);
        Assert.AreNotEqual(alex.Id, ivan.Id);
    }

    [TestMethod]
    public void PaletteDoesNotRepeatForActivePlayers()
    {
        var state = new GameState();
        for (int i = 0; i < 6; i++)
            Assert.IsNotNull(state.AddPlayer($"Player {i}"));
        Assert.AreEqual(6, state.GetPlayers().Select(p => p.Color).Distinct().Count());
        Assert.IsNull(state.AddPlayer("Seventh"));
        var first = state.GetPlayers()[0];
        state.RemovePlayer(first.Id);
        Assert.AreEqual(first.Color, state.AddPlayer("New player")!.Color);
    }

    [TestMethod]
    public void InvalidPointsAreRejected()
    {
        var state = new GameState();
        var player = state.AddPlayer("Alex")!;
        Assert.IsNull(state.AddPoint(player.Id, -0.1f, 0.5f));
        Assert.IsNull(state.AddPoint(player.Id, 0.5f, 1.1f));
        Assert.IsNull(state.AddPoint(player.Id, float.NaN, 0.5f));
        Assert.IsNull(state.AddPoint(player.Id, 0.5f, float.PositiveInfinity));
        Assert.IsNull(state.AddPoint("unknown", 0.5f, 0.5f));
        Assert.AreEqual(0, state.GetPoints().Count);
    }
}
