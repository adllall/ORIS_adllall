using System.Data;
using System.Globalization;

namespace MiniHttpServer.ORM;

public class EntityMapper
{
    public static object? ConvertValue(object? value, Type type)
    {
        if (value == null || value == DBNull.Value)
        {
            if (!type.IsValueType ||
                Nullable.GetUnderlyingType(type) != null)
            {
                return null;
            }

            return Activator.CreateInstance(type);
        }

        Type targetType =
            Nullable.GetUnderlyingType(type) ?? type;

        if (targetType.IsInstanceOfType(value))
            return value;

        if (targetType.IsEnum)
            return Enum.ToObject(targetType, value);

        return Convert.ChangeType(
            value, targetType, CultureInfo.InvariantCulture);
    }

    public static T Map<T>(IDataRecord reader)
        where T : class, new()
    {
        T entity = new();

        var properties = typeof(T).GetProperties()
            .Where(p => p.SetMethod?.IsPublic == true &&
                        !p.SetMethod.IsStatic &&
                        p.GetIndexParameters().Length == 0);

        var columns = new Dictionary<string, int>(
            StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < reader.FieldCount; i++)
        {
            columns[reader.GetName(i)] = i;
        }

        foreach (var property in properties)
        {
            if (columns.TryGetValue(property.Name, out int index))
            {
                object? value = ConvertValue(
                    reader.GetValue(index),
                    property.PropertyType);

                property.SetValue(entity, value);
            }
        }

        return entity;
    }
}
