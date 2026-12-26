using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing;

[TestClass]
public class ControllerRouterTests
{
    private readonly ControllerRouter router = new();

    [Controller]
    public class DemoController
    {
        [Get]
        public string Index()
        {
            return "Hello";
        }

        [Post]
        public string Submit()
        {
            return "OK";
        }
    }

    [TestMethod]
    public void FindController_ValidName_ReturnsController()
    {
        var types = new[] { typeof(DemoController) };

        var result = router.FindController(types, "demo");

        Assert.AreEqual(typeof(DemoController), result);
    }

    [TestMethod]
    public void FindController_UnknownName_ReturnsNull()
    {
        var types = new[] { typeof(DemoController) };

        var result = router.FindController(types, "unknown");

        Assert.IsNull(result);
    }

    [TestMethod]
    public void FindMethod_GetRequest_ReturnsMethod()
    {
        var type = typeof(DemoController);

        var result = router.FindMethod(type, "index", "GET");

        Assert.IsNotNull(result);
        Assert.AreEqual("Index", result.Name);
    }

    [TestMethod]
    public void FindMethod_PostRequest_ReturnsMethod()
    {
        var type = typeof(DemoController);

        var result = router.FindMethod(type, "submit", "POST");

        Assert.IsNotNull(result);
        Assert.AreEqual("Submit", result.Name);
    }

    [TestMethod]
    public void FindMethod_WrongHttpMethod_ReturnsNull()
    {
        var type = typeof(DemoController);

        var result = router.FindMethod(type, "index", "POST");

        Assert.IsNull(result);
    }

    [TestMethod]
    public void FindMethod_UnknownMethod_ReturnsNull()
    {
        var type = typeof(DemoController);

        var result = router.FindMethod(type, "unknown", "GET");

        Assert.IsNull(result);
    }
}
