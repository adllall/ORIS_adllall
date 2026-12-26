using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing;

[TestClass]
public class ParameterBinderTests
{
    private readonly ParameterBinder binder = new();

    public class DemoController
    {
        public string Details(int id, string name)
        {
            return $"{id}: {name}";
        }
    }

    [TestMethod]
    public void Parse_QueryParameters_ReturnsValues()
    {
        string query = "?id=1&name=Alex";

        var result = binder.Parse(query);

        Assert.AreEqual("1", result["id"]);
        Assert.AreEqual("Alex", result["name"]);
    }

    [TestMethod]
    public void Parse_BodyParameters_ReturnsValues()
    {
        string body = "id=5&name=Maria";

        var result = binder.Parse(body);

        Assert.AreEqual("5", result["id"]);
        Assert.AreEqual("Maria", result["name"]);
    }

    [TestMethod]
    public void Parse_EncodedValue_DecodesValue()
    {
        string body = "name=Alex+Smith";

        var result = binder.Parse(body);

        Assert.AreEqual("Alex Smith", result["name"]);
    }

    [TestMethod]
    public void Bind_ValidParameters_ReturnsArguments()
    {
        var method = typeof(DemoController).GetMethod("Details")!;
        var values = binder.Parse("id=1&name=Alex");

        var result = binder.Bind(method, values);

        Assert.AreEqual(1, result[0]);
        Assert.AreEqual("Alex", result[1]);
    }

    [TestMethod]
    public void Bind_InvalidNumber_ThrowsException()
    {
        var method = typeof(DemoController).GetMethod("Details")!;
        var values = binder.Parse("id=abc&name=Alex");

        Action action = () => binder.Bind(method, values);

        Assert.ThrowsException<FormatException>(action);
    }

    [TestMethod]
    public void Bind_MissingParameter_ThrowsException()
    {
        var method = typeof(DemoController).GetMethod("Details")!;
        var values = binder.Parse("id=1");

        Action action = () => binder.Bind(method, values);

        Assert.ThrowsException<ArgumentException>(action);
    }
}
