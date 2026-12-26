using System.Net;
using System.Reflection;
using System.Text;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.Routing;
using MiniHttpServer.Framework.Handler;

namespace MiniHttpServer.Framework.Handler;

public class ControllersHandler : RequestHandler
{
    private readonly ControllerRouter router = new();
    private readonly ParameterBinder binder = new();
    private readonly IUserSessionService sessionService;
    private readonly Type[] controllerTypes;

    public ControllersHandler(
        IUserSessionService sessionService,
        string? controllerNamespace = null,
        Assembly? controllerAssembly = null)
    {
        this.sessionService = sessionService;
        controllerAssembly ??= Assembly.GetEntryAssembly()!;
        controllerTypes = controllerAssembly.GetTypes()
            .Where(type => controllerNamespace is null || type.Namespace == controllerNamespace)
            .ToArray();
    }

    public override async Task HandleAsync(HttpListenerContext context)
    {
        string path = context.Request.Url?.AbsolutePath ?? "";
        string[] parts = path.Trim('/').Split('/');

        if (parts.Length != 2)
        {
            await HandleNextAsync(context);
            return;
        }

        var controller = router.FindController(controllerTypes, parts[0]);

        if (controller == null)
        {
            await HandleNextAsync(context);
            return;
        }

        var method = router.FindMethod(
            controller, parts[1], context.Request.HttpMethod);

        if (method == null)
        {
            await HandleNextAsync(context);
            return;
        }

        string? sessionId = context.Request.Cookies[IUserSessionService.CookieName]?.Value;
        if (!IsAuthorized(controller, method, sessionId, sessionService))
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.ContentLength64 = 0;
            return;
        }

        if (controller.Name == "AuthController" && method.Name == "Login" &&
            (!string.IsNullOrEmpty(context.Request.Url?.Query) || !context.Request.HasEntityBody))
        {
            await WriteResponse(context, "Bad Request", 400);
            return;
        }

        var values = binder.Parse(context.Request.Url?.Query ?? "");

        if (context.Request.HttpMethod == "POST" &&
            context.Request.HasEntityBody)
        {
            if (context.Request.ContentLength64 < 0 ||
                context.Request.ContentLength64 > 8192)
            {
                await WriteResponse(context, "Bad Request", 400);
                return;
            }

            if (context.Request.ContentType?.StartsWith(
                "application/x-www-form-urlencoded",
                StringComparison.OrdinalIgnoreCase) != true)
            {
                await WriteResponse(context, "Bad Request", 400);
                return;
            }

            using var reader = new StreamReader(
                context.Request.InputStream,
                context.Request.ContentEncoding);

            string body = await reader.ReadToEndAsync();

            foreach (var pair in binder.Parse(body))
                values[pair.Key] = pair.Value;
        }

        object?[] arguments;

        try
        {
            arguments = binder.Bind(method, values);
        }
        catch
        {
            await WriteResponse(context, "Неверные параметры", 400);
            return;
        }

        object? result;

        try
        {
            object? instance = Activator.CreateInstance(controller);

            if (instance is BaseController baseController)
                baseController.Initialize(context, sessionService);

            result = method.Invoke(instance, arguments);

            if (result is Task<IHttpResult> task)
                result = await task;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.GetBaseException().GetType().Name);

            await WriteResponse(context, "Ошибка сервера", 500);
            return;
        }

        if (result is IHttpResult httpResult)
            await httpResult.ExecuteAsync(context.Response);
        else
            await WriteResponse(
                context, result?.ToString() ?? "OK", 200);
    }

    public static bool IsAuthorized(Type controller, MethodInfo method,
        string? sessionId, IUserSessionService sessionService)
    {
        bool requiresAuthorization = controller.IsDefined(typeof(AuthorizeAttribute), inherit: true)
            || method.IsDefined(typeof(AuthorizeAttribute), inherit: true);

        if (!requiresAuthorization)
            return true;

        return sessionService.GetUserId(sessionId).HasValue;
    }

    private static async Task WriteResponse(
        HttpListenerContext context, string text, int status)
    {
        byte[] data = Encoding.UTF8.GetBytes(text);

        context.Response.StatusCode = status;
        context.Response.ContentType = "text/plain; charset=utf-8";
        context.Response.ContentLength64 = data.Length;

        await context.Response.OutputStream.WriteAsync(data);
    }
}
