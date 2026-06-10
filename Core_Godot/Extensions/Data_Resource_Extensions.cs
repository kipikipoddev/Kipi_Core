using System.IO;

namespace Core_Godot;

public static class Data_Resource_Extensions
{
    private const string Suffix = "*.tres";

    public static IEnumerable<Resource> Load_Resources(this string path) =>
        !Directory.Exists(path)
            ? []
            : Directory.GetFiles(path, Suffix, SearchOption.AllDirectories).Select(GD.Load);

    public static Dictionary<string, T> Load_Resources<T>(this string path)
        where T : Resource => path.Load_Resources().ToDictionary(r => r.Name(), r => (T)r);

    public static Data Add_Resources(this Data data, Data_Resource[] resources, object[] args) =>
        data.Add(resources.SelectMany(r => r.Map(args)));

    public static Data Add_Resource(this Data data, Data_Resource resource, object[] args) =>
        data.Add(resource.Map(args));

    public static string Name(this Resource resource)
    {
        var last = resource.ResourcePath.LastIndexOf('/') + 1;
        return resource.ResourcePath.Substring(last, resource.ResourcePath.Length - last - 5);
    }
}
