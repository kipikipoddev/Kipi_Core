namespace Core_Data;

public static class String_Extensions
{
    public static string To_Upper(this string str) =>
        string.Join("_", str.Split('_').Select(s => char.ToUpper(s[0]) + s[1..]));

    public static string Join(this IEnumerable<string> strings, string separator) =>
        string.Join(separator, strings);
}
