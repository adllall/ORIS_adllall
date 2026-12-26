using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Handler;
using MiniHttpServer.Services.Authentication;

namespace MiniHttpServer.Framework.UnitTests.Authentication;

[TestClass]
public class AuthorizationTests
{
    public class DemoController
    {
        public void Index() { }

        [Authorize]
        public void Profile() { }
    }

    [Authorize]
    public class ProtectedController
    {
        public void Index() { }
    }

    [TestMethod]
    public void PublicMethod_AllowsAnonymous()
    {
        var service = new UserSessionService();
        var type = typeof(DemoController);
        Assert.IsTrue(ControllersHandler.IsAuthorized(type,
            type.GetMethod(nameof(DemoController.Index))!, null, service));
    }

    [TestMethod]
    public void ProtectedMethod_RequiresSession()
    {
        var service = new UserSessionService();
        var type = typeof(DemoController);
        var method = type.GetMethod(nameof(DemoController.Profile))!;
        Assert.IsFalse(ControllersHandler.IsAuthorized(type, method, null, service));
        Assert.IsFalse(ControllersHandler.IsAuthorized(type, method, "unknown", service));
    }

    [TestMethod]
    public void ProtectedMethod_AllowsValidSession()
    {
        var service = new UserSessionService();
        var type = typeof(DemoController);
        string id = service.CreateSession(1);
        Assert.IsTrue(ControllersHandler.IsAuthorized(type,
            type.GetMethod(nameof(DemoController.Profile))!, id, service));
    }

    [TestMethod]
    public void ProtectedClass_RequiresSession()
    {
        var service = new UserSessionService();
        var type = typeof(ProtectedController);
        var method = type.GetMethod(nameof(ProtectedController.Index))!;
        Assert.IsFalse(ControllersHandler.IsAuthorized(type, method, null, service));
        string id = service.CreateSession(1);
        Assert.IsTrue(ControllersHandler.IsAuthorized(type, method, id, service));
        service.RemoveSession(id);
        Assert.IsFalse(ControllersHandler.IsAuthorized(type, method, id, service));
    }
}
