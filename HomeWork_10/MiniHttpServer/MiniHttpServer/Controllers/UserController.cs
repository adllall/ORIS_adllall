using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.ORM;
using MiniHttpServer.Models;

namespace MiniHttpServer.Controllers;

[Controller]
public class UserController : BaseController
{
    [Get]
    [Authorize]
    public IHttpResult Profile()
    {
        Context.Response.Headers[HttpResponseHeader.CacheControl] = "no-store";
        return Page("User/Profile.html", new { Title = "Личный кабинет" });
    }

    [Get]
    public async Task<IHttpResult> List()
    {
        string connectionString = Environment.GetEnvironmentVariable("MINI_HTTP_SERVER_CONNECTION_STRING")
            ?? ConfigurationManager.Instance.Settings.ConnectionString;

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return new JsonResult(new { Message = "Не настроено подключение к PostgreSQL" },
                (int)HttpStatusCode.ServiceUnavailable);
        }

        IOrmContext orm = new OrmContext(connectionString);
        var users = await orm.GetAllAsync<User>("Users");

        return Page("User/List.html", new { Users = users });
    }
}
