namespace Core_Data;

public static class Cache_Extensions
{
    private static readonly Dictionary<object, object> cache = [];

    public static T Cache<T>(this T obj) =>
        (T)(cache[obj] = cache.ContainsKey(obj) ? cache[obj] : obj);

    public static TReturn Cache<TReturn>(this Func<TReturn> func)
    {
        if (!cache.ContainsKey(func))
            cache[func] = func()!;
        return (TReturn)cache[func];
    }

    public static TReturn Cache<TInput, TReturn>(this Func<TInput, TReturn> func, TInput input)
    {
        var key = (func, input);
        if (!cache.ContainsKey(key))
            cache[key] = func(input)!;
        return (TReturn)cache[key];
    }

    public static TReturn Cache<TInput1, TInput2, TReturn>(
        this Func<TInput1, TInput2, TReturn> func,
        TInput1 input1,
        TInput2 input2
    )
    {
        var key = (func, input1, input2);
        if (!cache.ContainsKey(key))
            cache[key] = func(input1, input2)!;
        return (TReturn)cache[key];
    }
}
