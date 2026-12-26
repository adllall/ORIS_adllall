using System.Reflection;
using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.Routing;

public class ControllerRouter
{
    public MethodInfo? FindMethod(Type controller, string name, string httpMethod)
    {
        return controller.GetMethods(
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.DeclaredOnly)
            .FirstOrDefault(m =>
                m.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                (
                    httpMethod == "GET" &&
                    m.GetCustomAttribute<GetAttribute>() != null
                    ||
                    httpMethod == "POST" &&
                    m.GetCustomAttribute<PostAttribute>() != null
                ));
    }

    public Type? FindController(IEnumerable<Type> types, string name)
    {
        return types.FirstOrDefault(t =>
            t.Name.Equals(name + "Controller",
                StringComparison.OrdinalIgnoreCase) &&
            t.GetCustomAttribute<ControllerAttribute>() != null);
    }
}
