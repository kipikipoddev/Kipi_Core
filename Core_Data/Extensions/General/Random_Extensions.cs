namespace Core_Data;

public static class Random_Extensions
{
    public static Random Random = new();

    public static Guid Get_Guid()
    {
        var guidBytes = new byte[16];
        Random.NextBytes(guidBytes);
        return new Guid(guidBytes);
    }

    public static T Random_Item<T>(this List<T> values) => values[values.Count.Random_Int()];

    public static T? Random_Item<T>(this IEnumerable<T> list) =>
        list.Any() ? list.ToList()[Random.Next(list.Count())] : default;

    public static T Random_Item<T>(this T[] values) => values[values.Length.Random_Int()];

    public static int Random_Range(this int[] range) => range[1].Random_Int(range[0]);

    public static T Random_Item<T>(this Array values) =>
        (T)values.GetValue(Random.Next(values.Length))!;

    public static int Random_Int(this int to, int from = 0) => Random.Next(from, to);

    public static bool Random_Bool() => Random.Next(0, 2) == 1;

    public static T Random_Enum<T>(this Type enum_type)
        where T : Enum => Enum.GetValues(enum_type).Random_Item<T>();

    public static T Random_Enum<T>()
        where T : Enum
    {
        var values = Enum.GetValues(typeof(T));
        return (T)values.GetValue(Random.Next(values.Length))!;
    }

    public static T? Enum_With_Odds<T>(this Dictionary<T, int> odds)
        where T : Enum
    {
        var roll = Random.Next(odds.Values.Sum());
        var accumulator = 0;

        foreach (var kvp in odds)
        {
            accumulator += kvp.Value;
            if (roll < accumulator)
                return kvp.Key;
        }
        return default;
    }

    public static T? Random_Enum<T>(Dictionary<T, int> odds = null)
        where T : Enum
    {
        var roll = Random.Next(odds.Values.Sum());
        var accumulator = 0;

        foreach (var kvp in odds)
        {
            accumulator += kvp.Value;
            if (roll < accumulator)
                return kvp.Key;
        }
        return default;
    }

    public static string Random_String(this int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var result = new char[length];
        for (int i = 0; i < length; i++)
            result[i] = chars[Random.Next(chars.Length)];
        return new string(result);
    }
}
