namespace Core_Data;

public static class Premitive_Extensions
{
    public static bool Not(this bool value) => !value;

    public static void Times(this int length, Action action)
    {
        for (int i = 0; i < length; i++)
            action();
    }

    public static IEnumerable<T> For<T>(this int length, Func<int, T> action)
    {
        for (int i = 0; i < length; i++)
            yield return action(i);
    }

    public static int To_Int32(this object? value) => Convert.ToInt32(value);

    public static float To_Single(this object? value) => Convert.ToSingle(value);

    public static double To_Double(this object? value) => Convert.ToDouble(value);
}
