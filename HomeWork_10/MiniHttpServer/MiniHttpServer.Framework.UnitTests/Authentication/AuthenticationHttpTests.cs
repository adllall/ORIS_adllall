using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using MiniHttpServer.Controllers;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Handler;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Services.Authentication;
using MiniHttpServer.Framework;

namespace MiniHttpServer.Framework.UnitTests.Authentication;

[TestClass]
public class AuthenticationHttpTests
{
    private TestServer server = null!;

    [TestInitialize]
    public void StartServer() => server = new TestServer();

    [TestCleanup]
    public void StopServer() => server?.Dispose();

    [TestMethod]
    public async Task PublicAction_AllowsAnonymousRequests()
    {
        using var response = await server.Client.GetAsync("test/data");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    [TestMethod]
    [DataRow("user/profile")]
    [DataRow("classprotected/index")]
    public async Task ProtectedAction_RejectsMissingSession_AndAllowsValidSession(string route)
    {
        using var unauthorized = await server.Client.GetAsync(route);
        Assert.AreEqual(HttpStatusCode.Unauthorized, unauthorized.StatusCode);

        using var login = await LoginAsync("test123");
        Assert.AreEqual(HttpStatusCode.OK, login.StatusCode);

        using var authorized = await server.Client.GetAsync(route);
        Assert.AreEqual(HttpStatusCode.OK, authorized.StatusCode);
        Assert.AreEqual("text/html", authorized.Content.Headers.ContentType?.MediaType);
    }

    [TestMethod]
    public async Task Login_WrongPassword_ReturnsUnauthorizedWithoutCookie()
    {
        using var response = await LoginAsync("incorrect");

        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.IsFalse(response.Headers.Contains("Set-Cookie"));
        using var data = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.IsFalse(data.RootElement.GetProperty("Success").GetBoolean());
    }

    [TestMethod]
    public async Task Logout_ExpiresCookieAndInvalidatesOldSession()
    {
        using var login = await LoginAsync("test123");
        Assert.AreEqual(HttpStatusCode.OK, login.StatusCode);
        string loginCookie = login.Headers.GetValues("Set-Cookie").Single();
        Assert.IsTrue(loginCookie.Contains("HttpOnly", StringComparison.OrdinalIgnoreCase));
        Assert.IsTrue(loginCookie.Contains("Path=/", StringComparison.OrdinalIgnoreCase));
        string sessionPair = loginCookie.Split(';')[0];
        StringAssert.StartsWith(sessionPair, IUserSessionService.CookieName + "=");

        using var profile = await server.Client.GetAsync("user/profile");
        Assert.AreEqual(HttpStatusCode.OK, profile.StatusCode);
        StringAssert.Contains(WebUtility.HtmlDecode(await profile.Content.ReadAsStringAsync()), "<h1>Личный кабинет</h1>");

        using var logout = await server.Client.PostAsync("auth/logout", null);
        Assert.AreEqual(HttpStatusCode.OK, logout.StatusCode);
        Assert.IsNull(server.Cookies.GetCookies(server.Client.BaseAddress!)[IUserSessionService.CookieName]);

        using var request = new HttpRequestMessage(HttpMethod.Get, "user/profile");
        request.Headers.Add("Cookie", sessionPair);
        using var afterLogout = await server.Client.SendAsync(request);
        Assert.AreEqual(HttpStatusCode.Unauthorized, afterLogout.StatusCode);
    }

    [TestMethod]
    public async Task CookieController_SetsReadsAndDeletesCookie()
    {
        using var set = await server.Client.GetAsync("cookie/set");
        Assert.AreEqual(HttpStatusCode.OK, set.StatusCode);
        Assert.IsTrue(set.Headers.GetValues("Set-Cookie").Single().Contains("HttpOnly", StringComparison.OrdinalIgnoreCase));

        using var read = await server.Client.GetAsync("cookie/get");
        using var readBody = JsonDocument.Parse(await read.Content.ReadAsStringAsync());
        Assert.AreEqual("HelloWorld", readBody.RootElement.GetProperty("Value").GetString());

        using var delete = await server.Client.GetAsync("cookie/delete");
        Assert.AreEqual(HttpStatusCode.OK, delete.StatusCode);
        using var readAgain = await server.Client.GetAsync("cookie/get");
        using var readAgainBody = JsonDocument.Parse(await readAgain.Content.ReadAsStringAsync());
        Assert.AreEqual(JsonValueKind.Null, readAgainBody.RootElement.GetProperty("Value").ValueKind);
    }

    [TestMethod]
    public async Task StaticPage_ReturnsHtml()
    {
        using var response = await server.Client.GetAsync("login.html");
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    [TestMethod]
    public async Task Details_BindsQueryParameters()
    {
        using var response = await server.Client.GetAsync("test/details?id=7&name=Anna");
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        using var data = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.AreEqual(7, data.RootElement.GetProperty("Id").GetInt32());
        Assert.AreEqual("Anna", data.RootElement.GetProperty("Name").GetString());
    }

    private async Task<HttpResponseMessage> LoginAsync(string password)
    {
        using var body = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["login"] = "student",
            ["password"] = password
        });
        return await server.Client.PostAsync("auth/login", body);
    }

    private sealed class TestServer : IDisposable
    {
        private readonly HttpServer httpServer;

        public CookieContainer Cookies { get; } = new();
        public HttpClient Client { get; }

        public TestServer()
        {
            var portProbe = new TcpListener(IPAddress.Loopback, 0);
            portProbe.Start();
            int port = ((IPEndPoint)portProbe.LocalEndpoint).Port;
            portProbe.Stop();

            var sessions = new UserSessionService();
            var controllers = new ControllersHandler(sessions, controllerAssembly: typeof(AuthController).Assembly);
            var testControllers = new ControllersHandler(sessions, typeof(ClassProtectedController).Namespace!,
                typeof(ClassProtectedController).Assembly);
            controllers.SetNext(testControllers);
            var settings = new ServerSettings { Port = port };
            var staticFiles = new StaticFilesHandler(settings);
            testControllers.SetNext(staticFiles);
            staticFiles.SetNext(new NotFoundHandler());

            httpServer = new HttpServer(settings, controllers);
            httpServer.Start();
            Client = new HttpClient(new HttpClientHandler { CookieContainer = Cookies, UseProxy = false })
            {
                BaseAddress = new Uri($"http://127.0.0.1:{port}/"),
                Timeout = TimeSpan.FromSeconds(5)
            };
        }

        public void Dispose()
        {
            Client.Dispose();
            httpServer.Stop();
        }
    }
}

[Controller]
[Authorize]
public class ClassProtectedController : BaseController
{
    [Get]
    public IHttpResult Index() => Html("<h1>Тестовый контроллер</h1>");
}
