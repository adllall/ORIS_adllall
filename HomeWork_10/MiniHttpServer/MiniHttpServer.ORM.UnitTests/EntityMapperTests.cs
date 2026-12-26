using System.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.ORM;

namespace MiniHttpServer.ORM.UnitTests;

[TestClass]
public class EntityMapperTests
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string? Email { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
    }

    [TestMethod]
    public void MapUserTest()
    {
        var table = new DataTable();

        table.Columns.Add("id", typeof(int));
        table.Columns.Add("name", typeof(string));
        table.Columns.Add("age", typeof(int));

        table.Rows.Add(1, "Alex", 20);

        using var reader = table.CreateDataReader();
        reader.Read();

        var user = EntityMapper.Map<User>(reader);

        Assert.AreEqual(1, user.Id);
        Assert.AreEqual("Alex", user.Name);
        Assert.AreEqual(20, user.Age);
    }

    [TestMethod]
    public void MapProductTest()
    {
        var table = new DataTable();

        table.Columns.Add("id", typeof(int));
        table.Columns.Add("name", typeof(string));
        table.Columns.Add("price", typeof(decimal));

        table.Rows.Add(1, "Laptop", 50000m);

        using var reader = table.CreateDataReader();
        reader.Read();

        var product = EntityMapper.Map<Product>(reader);

        Assert.AreEqual(1, product.Id);
        Assert.AreEqual("Laptop", product.Name);
        Assert.AreEqual(50000m, product.Price);
    }

    [TestMethod]
    public void IgnoreCaseTest()
    {
        var table = new DataTable();

        table.Columns.Add("NAME", typeof(string));
        table.Rows.Add("Maria");

        using var reader = table.CreateDataReader();
        reader.Read();

        var user = EntityMapper.Map<User>(reader);

        Assert.AreEqual("Maria", user.Name);
    }

    [TestMethod]
    public void ConvertIntTest()
    {
        var result = EntityMapper.ConvertValue("25", typeof(int));

        Assert.AreEqual(25, result);
    }

    [TestMethod]
    public void ConvertDecimalTest()
    {
        var result = EntityMapper.ConvertValue(
            "1500.50", typeof(decimal));

        Assert.AreEqual(1500.50m, result);
    }

    [TestMethod]
    public void ConvertNullableTest()
    {
        var result = EntityMapper.ConvertValue(
            DBNull.Value, typeof(int?));

        Assert.IsNull(result);
    }

    [TestMethod]
    public void ConvertNullableValueTest()
    {
        var result = EntityMapper.ConvertValue(
            "20", typeof(int?));

        Assert.AreEqual(20, result);
    }

    [TestMethod]
    public void NullStringTest()
    {
        var result = EntityMapper.ConvertValue(
            DBNull.Value, typeof(string));

        Assert.IsNull(result);
    }

    [TestMethod]
    public void MissingColumnTest()
    {
        var table = new DataTable();

        table.Columns.Add("name", typeof(string));
        table.Rows.Add("Ivan");

        using var reader = table.CreateDataReader();
        reader.Read();

        var user = EntityMapper.Map<User>(reader);

        Assert.AreEqual("Ivan", user.Name);
        Assert.AreEqual(0, user.Id);
        Assert.AreEqual(0, user.Age);
    }

    [TestMethod]
    public void InvalidConversionTest()
    {
        Assert.ThrowsException<FormatException>(() =>
            EntityMapper.ConvertValue("abc", typeof(int)));
    }
}
