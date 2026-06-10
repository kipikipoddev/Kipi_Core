using System.Reflection;

namespace Core_Data;

public static class Obeject_Properties_Extensions
{
    public static IEnumerable<(PropertyInfo, PropertyInfo)> Get_Same_Properties(
        this object obj,
        object other_obj
    )
    {
        var method = Get_Type_Same_Properties;
        return method.Cache(obj.GetType(), other_obj.GetType());
    }

    public static IEnumerable<(PropertyInfo, PropertyInfo)> Get_Type_Same_Properties(
        Type type,
        Type other
    ) =>
        other == type
            ? other.GetProperties().Select(p => (p, p))
            : Get_Other_Same_Properties(type, other);

    private static IEnumerable<(PropertyInfo, PropertyInfo)> Get_Other_Same_Properties(
        Type type,
        Type other
    ) => Get_Same_Properties(type.GetProperties(), other.GetProperties());

    private static IEnumerable<(PropertyInfo, PropertyInfo)> Get_Same_Properties(
        PropertyInfo[] type_properties,
        PropertyInfo[] other_properties
    ) =>
        type_properties
            .Select(to_p => (to_p, Get_Propery(other_properties, to_p)))
            .Where(v => v.Item2 != null)!;

    private static PropertyInfo? Get_Propery(PropertyInfo[] from_properties, PropertyInfo to_p) =>
        from_properties.Get_Property(to_p.Name);

    private static PropertyInfo? Get_Property(this PropertyInfo[] properties, string name) =>
        properties.FirstOrDefault(p => p.Name == name);
}
