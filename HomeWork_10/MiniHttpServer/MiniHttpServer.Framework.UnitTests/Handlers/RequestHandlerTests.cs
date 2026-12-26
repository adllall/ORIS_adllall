using System.Net;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Handler;

namespace MiniHttpServer.Framework.UnitTests.Handlers;

[TestClass]
public class RequestHandlerTests
{
    private class TestHandler : RequestHandler
    {
        public bool Called { get; private set; }

        public override async Task HandleAsync(HttpListenerContext context)
        {
            Called = true;

            await HandleNextAsync(context);
        }
    }

    [TestMethod]
    public async Task HandleAsync_NextHandler_CallsNext()
    {
        var first = new TestHandler();
        var second = new TestHandler();

        first.SetNext(second);

        await first.HandleAsync(null!);

        Assert.IsTrue(first.Called);
        Assert.IsTrue(second.Called);
    }

    [TestMethod]
    public async Task HandleAsync_WithoutNext_Completes()
    {
        var handler = new TestHandler();

        await handler.HandleAsync(null!);

        Assert.IsTrue(handler.Called);
    }

    [TestMethod]
    public async Task HandleAsync_ThreeHandlers_CallsAll()
    {
        var first = new TestHandler();
        var second = new TestHandler();
        var third = new TestHandler();

        first.SetNext(second);
        second.SetNext(third);

        await first.HandleAsync(null!);

        Assert.IsTrue(first.Called);
        Assert.IsTrue(second.Called);
        Assert.IsTrue(third.Called);
    }
}
