using System.Collections;
using System.Net;
using System.Text.RegularExpressions;

namespace MiniHttpServer.HtmlTemplating;

public class HtmlTemplateRenderer : IHtmlTemplateRenderer
{
    public string RenderFromString(string htmlTemplate, object dataModel)
    {
        return Render(htmlTemplate, dataModel, new Dictionary<string, object?>());
    }

    public string RenderFromFile(string filePath, object dataModel)
    {
        return RenderFromString(File.ReadAllText(filePath), dataModel);
    }

    public string RenderToFile(string inputFilePath, string outputFilePath, object dataModel)
    {
        string result = RenderFromFile(inputFilePath, dataModel);
        File.WriteAllText(outputFilePath, result);
        return result;
    }

    private string Render(string text, object model, Dictionary<string, object?> variables)
    {
        var regex = new Regex(@"\$if\(([^)]*)\)|\$foreach\(([^)]*)\)|\$else\b|\$endif\b|\$endfor\b");

        while (true)
        {
            var start = regex.Match(text);

            if (!start.Success)
                break;

            bool isIf = start.Value.StartsWith("$if(");

            if (!isIf && !start.Value.StartsWith("$foreach("))
                throw new Exception("Ошибка шаблона");

            int depth = 1;
            int elseIndex = -1;
            Match? end = null;

            foreach (Match match in regex.Matches(text, start.Index + start.Length))
            {
                if (match.Value.StartsWith("$if(") ||
                    match.Value.StartsWith("$foreach("))
                    depth++;

                else if (match.Value == "$endif" || match.Value == "$endfor")
                    depth--;

                else if (match.Value == "$else" && depth == 1)
                    elseIndex = match.Index;

                if (depth == 0)
                {
                    end = match;
                    break;
                }
            }

            if (end == null)
                throw new Exception("Шаблон не закрыт");
            string expected = isIf ? "$endif" : "$endfor";

            if (end.Value != expected)
                throw new Exception("Ожидался " + expected);
            int begin = start.Index + start.Length;
            string body = text.Substring(begin, end.Index - begin);
            string result = "";

            if (isIf)
            {
                string condition = start.Groups[1].Value.Trim();

                if (GetValue(model, variables, condition) is true)
                {
                    if (elseIndex != -1)
                        body = text.Substring(begin, elseIndex - begin);

                    result = Render(body, model, variables);
                }
                else if (elseIndex != -1)
                {
                    int index = elseIndex + 5;
                    body = text.Substring(index, end.Index - index);

                    result = Render(body, model, variables);
                }
            }
            else
            {
                var loop = Regex.Match(start.Groups[2].Value,
                    @"^\s*var\s+(\w+)\s+in\s+([\w.]+)\s*$");

                if (!loop.Success)
                    throw new Exception("Ошибка foreach");

                string name = loop.Groups[1].Value;
                string path = loop.Groups[2].Value;

                if (GetValue(model, variables, path) is IEnumerable items)
                {
                    foreach (var item in items)
                    {
                        var local = new Dictionary<string, object?>(variables);
                        local[name] = item;

                        result += Render(body, model, local);
                    }
                }
            }

            text = text[..start.Index] + result +
                   text[(end.Index + end.Length)..];
        }

        return Regex.Replace(text, @"\$\{([^}]+)\}", match =>
        {
            var value = GetValue(model, variables, match.Groups[1].Value.Trim());

            return WebUtility.HtmlEncode(value?.ToString() ?? "");
        });
    }

    private object? GetValue(object model, Dictionary<string, object?> variables, string path)
    {
        string[] parts = path.Split('.');
        object? value = model;
        int start = 0;

        if (variables.TryGetValue(parts[0], out var variable))
        {
            value = variable;
            start = 1;
        }

        for (int i = start; i < parts.Length; i++)
        {
            value = value?.GetType()
                .GetProperty(parts[i])?.GetValue(value);
        }

        return value;
    }
}
