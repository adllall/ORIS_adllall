namespace MiniHttpServer.HtmlTemplating;

public interface IHtmlTemplateRenderer
{
    /// <summary>Обработка строки.</summary>
    string RenderFromString(string htmlTemplate, object dataModel);

    /// <summary>Обработка файла.</summary>
    string RenderFromFile(string filePath, object dataModel);

    /// <summary>Сохранение результата в файл.</summary>
    string RenderToFile(string inputFilePath, string outputFilePath, object dataModel);
}
