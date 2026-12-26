using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.ORM;

namespace MiniHttpServer.ORM.UnitTests;

[TestClass]
public class SqlGeneratorTests
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
    }

    public class EmptyEntity
    {
        public int Id { get; set; }
    }

    [TestMethod]
    public void ValidIdentifier()
    {
        string result = SqlGenerator.EscapeIdentifier("Users");

        Assert.AreEqual("\"users\"", result);
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow("123Users")]
    [DataRow("User Name")]
    [DataRow("Users; DROP TABLE Users")]
    public void InvalidIdentifier(string name)
    {
        Assert.ThrowsException<ArgumentException>(
            () => SqlGenerator.EscapeIdentifier(name));
    }

    [TestMethod]
    public void SelectAllTest()
    {
        string result = SqlGenerator.SelectAll("Users");

        Assert.AreEqual("SELECT * FROM \"users\"", result);
    }

    [TestMethod]
    public void InsertUserTest()
    {
        string result = SqlGenerator.Insert<User>("Users");

        Assert.AreEqual(
            "INSERT INTO \"users\" (\"name\", \"age\") VALUES (@Name, @Age)",
            result);
    }

    [TestMethod]
    public void InsertProductTest()
    {
        string result = SqlGenerator.Insert<Product>("Products");

        Assert.AreEqual(
            "INSERT INTO \"products\" (\"name\", \"price\") VALUES (@Name, @Price)",
            result);
    }

    [TestMethod]
    public void UpdateTest()
    {
        string result = SqlGenerator.Update<User>("Users");

        Assert.AreEqual(
            "UPDATE \"users\" SET \"name\" = @Name, \"age\" = @Age WHERE id = @id",
            result);
    }

    [TestMethod]
    public void UpdateWithoutId()
    {
        string result = SqlGenerator.Update<User>("Users");

        Assert.IsFalse(result.Contains("\"id\" ="));
    }

    [TestMethod]
    public void DeleteTest()
    {
        string result = SqlGenerator.Delete("Users");

        Assert.AreEqual(
            "DELETE FROM \"users\" WHERE id = @id",
            result);
    }

    [TestMethod]
    public void EmptyInsertTest()
    {
        Assert.ThrowsException<ArgumentException>(
            () => SqlGenerator.Insert<EmptyEntity>("Users"));
    }

    [TestMethod]
    public void EmptyUpdateTest()
    {
        Assert.ThrowsException<ArgumentException>(
            () => SqlGenerator.Update<EmptyEntity>("Users"));
    }
}
