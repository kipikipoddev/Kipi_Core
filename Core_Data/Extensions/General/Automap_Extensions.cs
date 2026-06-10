using System.Reflection;
using Newtonsoft.Json;

namespace Core_Data;

public static class Automap_Extensions
{
    public static T Automap_From<T>(this T object_to, object object_from)
        where T : notnull => object_from.Automap(object_to);

    public static T Automap<T>(this object object_from, T object_to)
        where T : notnull
    {
        foreach (var (to, from) in object_to.Get_Same_Properties(object_from))
            if (Should_Automap(to, from))
                to.SetValue(object_to, from.GetValue(object_from));
        return object_to;
    }

    public static T Automap_To<T>(this object object_from)
        where T : notnull => (T)object_from.Automap_To(typeof(T));

    public static object Automap_To(this object object_from, Type type_to) =>
        Activator.CreateInstance(type_to, object_from.Get_Constractor_Args(type_to))!;

    private static bool Should_Automap(PropertyInfo to, PropertyInfo from) =>
        from.CanRead && to.CanWrite && !Has_Ignore_Attribute(from);

    private static bool Has_Ignore_Attribute(this PropertyInfo property) =>
        property.GetCustomAttribute<IgnoreAutomapAttribute>() != null
        || property.GetCustomAttribute<JsonIgnoreAttribute>() != null;
}
