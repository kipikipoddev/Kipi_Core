using System.Collections;

namespace Core_Data;

public static class IEnumerable_Extensions
{
    public static IEnumerable<TResult> Select_Not_Null<TValue, TResult>(
        this IEnumerable<TValue> list,
        Func<TValue, TResult> selector
    )
    {
        foreach (var item in list)
        {
            var result = selector(item);
            if (result != null)
                yield return result;
        }
    }

    public static TResult[] Select_Array<TItem, TResult>(
        this IEnumerable<TItem> items,
        Func<TItem, TResult> func
    ) => items.Select(func).ToArray();

    public static IEnumerable<T> For_Each<T>(this IEnumerable<T> objs, Action<T> action)
    {
        foreach (var o in objs)
        {
            action(o);
            yield return o;
        }
    }

    public static void Action<T>(this IEnumerable<T> objs, Action<T> action)
    {
        foreach (var o in objs)
            action(o);
    }

    public static IEnumerable<T> Union<T>(this IEnumerable<T> objs, T item)
    {
        foreach (var o in objs)
            yield return o;
        yield return item;
    }

    public static IEnumerable<T> Union<T>(this T item, IEnumerable<T> objs)
    {
        yield return item;
        foreach (var o in objs)
            yield return o;
    }

    public static T? Get_After<T>(this IEnumerable<T> objs, T? item)
        where T : notnull
    {
        return item == null
            ? objs.FirstOrDefault()
            : objs.SkipWhile(o => !o.Equals(item)).Skip(1).FirstOrDefault();
    }

    public static T First<T>(this IEnumerable list) => list.OfType<T>().First();

    public static T? FirstOrDefault<T>(this IEnumerable list) => list.OfType<T>().FirstOrDefault();

    public static T First<T>(this IEnumerable list, Func<T, bool> predicate) =>
        list.OfType<T>().First(predicate);

    public static T? FirstOrDefault<T>(this IEnumerable<T> list, Type type) =>
        list.FirstOrDefault(i => i.GetType().IsAssignableTo(type));

    public static object Convert_Array<T>(this List<T> list, Type type)
    {
        var array = Array.CreateInstance(type, list.Count);
        for (int i = 0; i < list.Count; i++)
            array.SetValue(list[i], i);
        return array;
    }
}
