using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Results;
using System.Text.Json;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public class JsonResultTests
{
    [TestMethod]
    public void GetContent_ValidObject_ReturnsJson()
    {
        var model = new { Name = "Alex", Age = 20 };
        var result = new JsonResult(model);

        string json = result.GetContent();

        using var document = JsonDocument.Parse(json);

        Assert.AreEqual("Alex",
            document.RootElement.GetProperty("Name").GetString());

        Assert.AreEqual(20,
            document.RootElement.GetProperty("Age").GetInt32());
    }

    [TestMethod]
    public void GetContent_Array_ReturnsJsonArray()
    {
        var result = new JsonResult(new[] { 1, 2, 3 });

        string json = result.GetContent();

        Assert.AreEqual("[1,2,3]", json);
    }

    [TestMethod]
    public void ContentType_JsonResult_ReturnsJsonType()
    {
        var result = new JsonResult(new { Name = "Alex" });

        string type = result.ContentType;

        Assert.AreEqual("application/json; charset=utf-8", type);
    }
}
