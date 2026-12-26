using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public class PageResultTests
{
    private class FakeRenderer : IHtmlTemplateRenderer
    {
        public string? LastPath { get; private set; }
        public object? LastModel { get; private set; }

        public string RenderFromString(string htmlTemplate, object dataModel)
        {
            return "<h1>Test</h1>";
        }

        public string RenderFromFile(string filePath, object dataModel)
        {
            LastPath = filePath;
            LastModel = dataModel;

            return "<h1>Test</h1>";
        }

        public string RenderToFile(string inputFilePath,
            string outputFilePath, object dataModel)
        {
            return "<h1>Test</h1>";
        }
    }

    [TestMethod]
    public void GetContent_FakeRenderer_ReturnsHtml()
    {
        var renderer = new FakeRenderer();
        var model = new { Name = "Alex" };
        var result = new PageResult("Profile.html", model, renderer);

        string html = result.GetContent();

        Assert.AreEqual("<h1>Test</h1>", html);
    }

    [TestMethod]
    public void GetContent_ValidPath_PassesPathToRenderer()
    {
        var renderer = new FakeRenderer();
        var result = new PageResult(
            "Profile.html", new { Name = "Alex" }, renderer);

        result.GetContent();

        Assert.AreEqual("Profile.html", renderer.LastPath);
    }

    [TestMethod]
    public void GetContent_ValidModel_PassesModelToRenderer()
    {
        var renderer = new FakeRenderer();
        var model = new { Name = "Alex" };
        var result = new PageResult("Profile.html", model, renderer);

        result.GetContent();

        Assert.AreSame(model, renderer.LastModel);
    }
}
