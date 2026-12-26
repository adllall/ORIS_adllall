using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.UnitTests.Content;

[TestClass]
public class MimeTypeProviderTests
{
    [TestMethod]
    [DataRow("index.html", "text/html")]
    [DataRow("style.css", "text/css")]
    [DataRow("logo.png", "image/png")]
    [DataRow("photo.jpg", "image/jpeg")]
    public void GetMimeType_KnownExtension_ReturnsMimeType(
        string file, string expected)
    {
        string result = MimeTypeProvider.GetMimeType(file);

        Assert.AreEqual(expected, result.Split(';')[0]);
    }

    [TestMethod]
    public void GetMimeType_UnknownExtension_ReturnsDefault()
    {
        string file = "file.unknown";

        string result = MimeTypeProvider.GetMimeType(file);

        Assert.AreEqual("application/octet-stream", result);
    }
}
