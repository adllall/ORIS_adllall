using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;

[TestClass]
public class HtmlTemplateRendererTests
{
    private readonly HtmlTemplateRenderer renderer = new();

    [TestMethod]
    public void RenderFromString_ValidProperty_ReplacesPlaceholder()
    {
        var model = new { Name = "Adelinka" };
        string template = "<h1>${Name}</h1>";

        string result = renderer.RenderFromString(template, model);

        Assert.AreEqual("<h1>Adelinka</h1>", result);
    }

    [TestMethod]
    public void RenderFromString_MultipleProperties_ReplacesAllPlaceholders()
    {
        var model = new { Name = "Adelinka", Age = 20 };
        string template = "${Name}, ${Age}";

        string result = renderer.RenderFromString(template, model);

        Assert.AreEqual("Adelinka, 20", result);
    }

    [TestMethod]
    public void RenderFromString_RepeatedProperty_ReplacesAllOccurrences()
    {
        var model = new { Name = "Adelinka" };
        string template = "${Name} ${Name}";

        string result = renderer.RenderFromString(template, model);

        Assert.AreEqual("Adelinka Adelinka", result);
    }

    [TestMethod]
    public void RenderFromString_NestedProperty_ReplacesPlaceholder()
    {
        var model = new
        {
            User = new { Name = "Maria" }
        };

        string result = renderer.RenderFromString("${User.Name}", model);

        Assert.AreEqual("Maria", result);
    }

    [TestMethod]
    public void RenderFromString_EmptyTemplate_ReturnsEmptyString()
    {
        var model = new { Name = "Adelinka" };

        string result = renderer.RenderFromString("", model);

        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void RenderFromString_TrueCondition_RendersIfBlock()
    {
        var model = new { IsActive = true };
        string template = "$if(IsActive)Active$endif";

        string result = renderer.RenderFromString(template, model);

        Assert.AreEqual("Active", result);
    }

    [TestMethod]
    public void RenderFromString_FalseCondition_ReturnsEmptyString()
    {
        var model = new { IsActive = false };
        string template = "$if(IsActive)Active$endif";

        string result = renderer.RenderFromString(template, model);

        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void RenderFromString_IfElse_RendersElseBlock()
    {
        var model = new { IsActive = false };
        string template = "$if(IsActive)Active$else Inactive$endif";

        string result = renderer.RenderFromString(template, model);

        Assert.AreEqual(" Inactive", result);
    }

    [TestMethod]
    public void RenderFromString_Collection_RendersAllItems()
    {
        var model = new
        {
            Items = new[] { "A", "B", "C" }
        };

        string template = "$foreach(var item in Items)<p>${item}</p>$endfor";

        string result = renderer.RenderFromString(template, model);

        Assert.AreEqual("<p>A</p><p>B</p><p>C</p>", result);
    }

    [TestMethod]
    public void RenderFromString_EmptyCollection_ReturnsNoItems()
    {
        var model = new
        {
            Items = Array.Empty<string>()
        };

        string template = "$foreach(var item in Items)${item}$endfor";

        string result = renderer.RenderFromString(template, model);

        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void RenderFromString_NestedConditions_RendersInnerBlock()
    {
        var model = new
        {
            IsActive = true,
            IsAdmin = true
        };

        string template = "$if(IsActive)$if(IsAdmin)Admin$endif$endif";

        string result = renderer.RenderFromString(template, model);

        Assert.AreEqual("Admin", result);
    }

    [TestMethod]
    public void RenderFromString_NestedLoops_RendersAllItems()
    {
        var model = new
        {
            Groups = new[]
            {
                new { Items = new[] { "A", "B" } },
                new { Items = new[] { "C", "D" } }
            }
        };

        string template =
            "$foreach(var group in Groups)" +
            "$foreach(var item in group.Items)" +
            "${item}$endfor$endfor";

        string result = renderer.RenderFromString(template, model);

        Assert.AreEqual("ABCD", result);
    }

    [TestMethod]
    public void RenderFromString_LoopWithCondition_RendersActiveUsers()
    {
        var model = new
        {
            Users = new[]
            {
                new { Name = "Adelinka", IsActive = true },
                new { Name = "Maria", IsActive = false },
                new { Name = "Ivan", IsActive = true }
            }
        };

        string template =
            "$foreach(var user in Users)" +
            "$if(user.IsActive)${user.Name} $endif" +
            "$endfor";

        string result = renderer.RenderFromString(template, model);

        Assert.AreEqual("Adelinka Ivan ", result);
    }

    [TestMethod]
    public void RenderFromString_UnclosedCondition_ThrowsException()
    {
        var model = new { IsActive = true };
        string template = "$if(IsActive)Active";

        Action action = () => renderer.RenderFromString(template, model);

        Assert.ThrowsException<Exception>(action);
    }

    [TestMethod]
    public void RenderFromString_InvalidLoop_ThrowsException()
    {
        var model = new { Items = new[] { "A", "B" } };
        string template = "$foreach(Items)${item}$endfor";

        Action action = () => renderer.RenderFromString(template, model);

        Assert.ThrowsException<Exception>(action);
    }

    [TestMethod]
    public void RenderFromString_HtmlProperty_EncodesValue()
    {
        var model = new { Name = "<b>Adelinka</b>" };

        string result = renderer.RenderFromString("${Name}", model);

        Assert.AreEqual("&lt;b&gt;Adelinka&lt;/b&gt;", result);
    }
    [TestMethod]
    public void RenderFromString_WrongClosingTag_ThrowsException()
    {
        var model = new { IsActive = true };
        string template = "$if(IsActive)Active$endfor";

        Action action = () => renderer.RenderFromString(template, model);

        Assert.ThrowsException<Exception>(action);
    }
}
