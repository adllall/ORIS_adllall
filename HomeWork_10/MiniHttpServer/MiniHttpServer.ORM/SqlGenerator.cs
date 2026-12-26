using System.Reflection;
using System.Text.RegularExpressions;

namespace MiniHttpServer.ORM;

public class SqlGenerator
{
    public static string EscapeIdentifier(string name)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            !Regex.IsMatch(name, @"\A[A-Za-z_][A-Za-z0-9_]*\z"))
        {
            throw new ArgumentException("Некорректное имя");
        }

        return "\"" + name.ToLowerInvariant() + "\"";
    }

    public static PropertyInfo[] GetProperties<T>()
    {
        return typeof(T).GetProperties()
            .Where(p => p.GetMethod?.IsPublic == true &&
                        !p.GetMethod.IsStatic &&
                        p.GetIndexParameters().Length == 0 &&
                        !p.Name.Equals("Id",
                            StringComparison.OrdinalIgnoreCase))
            .ToArray();
    }

    public static string SelectAll(string tableName)
    {
        return $"SELECT * FROM {EscapeIdentifier(tableName)}";
    }

    public static string Insert<T>(string tableName)
    {
        var properties = GetProperties<T>();

        if (properties.Length == 0)
            throw new ArgumentException("Нет полей для добавления");

        string columns = string.Join(", ",
            properties.Select(p => EscapeIdentifier(p.Name)));

        string values = string.Join(", ",
            properties.Select(p => "@" + p.Name));

        return $"INSERT INTO {EscapeIdentifier(tableName)} " +
               $"({columns}) VALUES ({values})";
    }

    public static string Update<T>(string tableName)
    {
        var properties = GetProperties<T>();

        if (properties.Length == 0)
            throw new ArgumentException("Нет полей для изменения");

        string values = string.Join(", ",
            properties.Select(p =>
                $"{EscapeIdentifier(p.Name)} = @{p.Name}"));

        return $"UPDATE {EscapeIdentifier(tableName)} " +
               $"SET {values} WHERE id = @id";
    }

    public static string Delete(string tableName)
    {
        return $"DELETE FROM {EscapeIdentifier(tableName)} " +
               "WHERE id = @id";
    }
}
