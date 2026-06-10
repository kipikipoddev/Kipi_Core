namespace Core_Data;

public static class Array_Extensions
{
    public static T[] Without<T>(this T[] items, T item) =>
        items.Where(i => !i.Equals(item)).ToArray();

    public static T[] Add<T>(this T[] items, T item) => items.Union(item).ToArray();
}
