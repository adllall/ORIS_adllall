using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public class HtmlResultTests
{
    [TestMethod]
    public void GetContent_ValidHtml_ReturnsHtml()
    {
        var result = new HtmlResult("<h1>Hello</h1>");

        string content = result.GetContent();

        Assert.AreEqual("<h1>Hello</h1>", content);
    }

    [TestMethod]
    public void GetContent_EmptyHtml_ReturnsEmptyString()
    {
        var result = new HtmlResult("");

        string content = result.GetContent();

        Assert.AreEqual("", content);
    }

    [TestMethod]
    public void ContentType_HtmlResult_ReturnsHtmlType()
    {
        var result = new HtmlResult("<p>Hello</p>");

        string type = result.ContentType;

        Assert.AreEqual("text/html; charset=utf-8", type);
    }
}
