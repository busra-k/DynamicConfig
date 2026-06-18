using System.Globalization;
using DynamicConfig.Core.Models;

namespace DynamicConfig.Core.Conversion;

public static class ConfigurationTypeConverter
{
    public static T Convert<T>(ConfigurationItem item)
    {
        var targetType = typeof(T);
        var normalizedType = item.Type.Trim().ToLowerInvariant();

        if (targetType == typeof(string))
        {
            return (T)(object)item.Value;
        }

        if (targetType == typeof(int))
        {
            if (normalizedType is not ("int" or "integer"))
            {
                throw new InvalidCastException(
                    $"Configuration key '{item.Name}' is type '{item.Type}', but int was requested.");
            }

            return (T)(object)int.Parse(item.Value, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(double))
        {
            if (normalizedType is not ("double" or "float" or "decimal"))
            {
                throw new InvalidCastException(
                    $"Configuration key '{item.Name}' is type '{item.Type}', but double was requested.");
            }

            return (T)(object)double.Parse(item.Value, CultureInfo.InvariantCulture);
        }

        if (targetType == typeof(bool))
        {
            if (normalizedType is not ("bool" or "boolean"))
            {
                throw new InvalidCastException(
                    $"Configuration key '{item.Name}' is type '{item.Type}', but bool was requested.");
            }

            return (T)(object)ParseBoolean(item.Value);
        }

        throw new NotSupportedException($"Type '{targetType.Name}' is not supported.");
    }

    private static bool ParseBoolean(string value)
    {
        if (bool.TryParse(value, out var result))
        {
            return result;
        }

        return value.Trim() switch
        {
            "1" => true,
            "0" => false,
            _ => throw new FormatException($"Value '{value}' is not a valid boolean.")
        };
    }
}
