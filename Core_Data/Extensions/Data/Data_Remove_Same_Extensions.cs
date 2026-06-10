using System.Reflection;

namespace Core_Data;

public static class Data_Remove_Same_Extensions
{
    public static bool Remove_Same<T>(this T data, T other)
        where T : Data
    {
        var is_same = data.Children.Count == other.Children.Count;
        var other_ids = other.Children.ToDictionary(c => c.Id, c => c);
        foreach (var child in data.Children.ToArray())
            if (other_ids.TryGetValue(child.Id, out Data? value))
            {
                var child_same = child.Remove_Same(value);
                if (child_same && child.Is_Same(value))
                    child.Remove_Self();
                else
                    is_same = false;
            }

        return is_same;
    }

    public static bool Is_Same<T>(this T data, T other)
        where T : Data =>
        data.GetType().GetProperties().All(p => p.Is_Equals(data, other))
        && data.GetType().GetFields().All(f => f.Is_Equals(data, other));

    private static bool Is_Equals(this PropertyInfo p, object data, object other) =>
        p.DeclaringType == typeof(Data) || Is_Equals(p.GetValue(data), p.GetValue(other));

    private static bool Is_Equals(this FieldInfo f, object data, object other) =>
        Is_Equals(f.GetValue(data), f.GetValue(other));

    private static bool Is_Equals(object? value, object? other_value) =>
        value == null ? other_value == null : value.Equals(other_value);
}
