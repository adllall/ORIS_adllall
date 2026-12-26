using System.Net;
using System.Reflection;
using System.Globalization;

namespace MiniHttpServer.Framework.Routing;

public class ParameterBinder
{
    public Dictionary<string, string> Parse(string text)
    {
        var values = new Dictionary<string, string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (string pair in text.TrimStart('?').Split('&'))
        {
            string[] field = pair.Split('=', 2);

            if (field.Length == 2)
            {
                values[WebUtility.UrlDecode(field[0])] =
                    WebUtility.UrlDecode(field[1]);
            }
        }

        return values;
    }

    public object?[] Bind(MethodInfo method,
        Dictionary<string, string> values)
    {
        var parameters = method.GetParameters();
        var arguments = new object?[parameters.Length];

        for (int i = 0; i < parameters.Length; i++)
        {
            string name = parameters[i].Name ?? "";

            if (!values.TryGetValue(name, out string? value))
                throw new ArgumentException("Нет параметра: " + name);

            arguments[i] = Convert.ChangeType(
                value,
                parameters[i].ParameterType,
                CultureInfo.InvariantCulture);
        }

        return arguments;
    }
}
