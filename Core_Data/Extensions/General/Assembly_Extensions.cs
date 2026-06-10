using System.Reflection;

namespace Core_Data;

public static class Assembly_Extensions
{
    private static readonly HashSet<Assembly> Assemblies =
    [
        typeof(Assembly_Extensions).Assembly,
        Assembly.GetExecutingAssembly(),
    ];

    public static void Add(this Assembly assembly) => Assemblies.Add(assembly);

    public static MethodInfo[] Get_Methods()
    {
        var method = Get_Methods_P;
        return method.Cache();
    }

    public static Type? Get_Type(this string type_name)
    {
        var method = Get_Type_P;
        return method.Cache(type_name);
    }

    private static MethodInfo[] Get_Methods_P() =>
        Get_Types().SelectMany(t => t.GetMethods()).ToArray();

    private static Type[] Get_Types()
    {
        var method = Get_Types_P;
        return method.Cache();
    }

    private static Type? Get_Type_P(this string type_name) =>
        Get_Types().FirstOrDefault(t => t.Name == type_name);

    private static Type[] Get_Types_P() => Assemblies.SelectMany(a => a.GetTypes()).ToArray();
}
