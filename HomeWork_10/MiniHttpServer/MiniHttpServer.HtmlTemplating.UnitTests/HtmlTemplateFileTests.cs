using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;

[TestClass]
public class HtmlTemplateFileTests
{
    private readonly HtmlTemplateRenderer renderer = new();

    [TestMethod]
    public void RenderFromFile_ValidFile_ReturnsHtml()
    {
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, "<h1>${Name}</h1>");
            var model = new { Name = "Adelinka" };

            string result = renderer.RenderFromFile(path, model);

            Assert.AreEqual("<h1>Adelinka</h1>", result);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void RenderToFile_ValidTemplate_SavesHtml()
    {
        string input = Path.GetTempFileName();
        string output = Path.GetTempFileName();

        try
        {
            File.WriteAllText(input, "<p>${Name}</p>");
            var model = new { Name = "Maria" };

            string result = renderer.RenderToFile(input, output, model);

            Assert.AreEqual("<p>Maria</p>", result);
            Assert.AreEqual("<p>Maria</p>", File.ReadAllText(output));
        }
        finally
        {
            File.Delete(input);
            File.Delete(output);
        }
    }
}
