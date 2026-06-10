namespace Core_Data;

public static class Object_Reflection_Extensions
{
    public static object[] Get_Constractor_Args(this object obj, Type type_to) =>
        Get_Constractor_Args(type_to, obj.Get_All_Values());

    public static Dictionary<string, object> Get_All_Values(this object obj) =>
        obj.Get_Properties_Value().Union(obj.Get_Fields_Value());

    private static Dictionary<string, object> Get_Properties_Value(this object obj) =>
        obj.GetType().GetProperties().ToDictionary(p => p.Name.ToLower(), p => p.GetValue(obj))!;

    private static Dictionary<string, object> Get_Fields_Value(this object obj) =>
        obj.GetType().GetFields().ToDictionary(p => p.Name.ToLower(), p => p.GetValue(obj))!;

    private static object[] Get_Constractor_Args(
        Type type,
        Dictionary<string, object> properties
    ) =>
        type.GetConstructors()[0]
            .GetParameters()
            .Select(parameter => properties[parameter.Name!.ToLower()])
            .ToArray();
}
