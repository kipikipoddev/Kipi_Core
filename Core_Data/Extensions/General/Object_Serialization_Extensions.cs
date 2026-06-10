using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace Core_Data;

public static class Object_Serialization_Extensions
{
    private static readonly JsonSerializerSettings settings = new JsonSerializerSettings
    {
        TypeNameHandling = TypeNameHandling.Objects,
        Formatting = Formatting.Indented,
        NullValueHandling = NullValueHandling.Ignore,
        ContractResolver = new DefaultContractResolver
        {
            NamingStrategy = new SnakeCaseNamingStrategy(),
        },
    };

    public static string Serialize(this object obj) => JsonConvert.SerializeObject(obj, settings);

    public static object Deserialize(this string str) =>
        JsonConvert.DeserializeObject(str, settings)!;

    public static T Deserialize<T>(this string str) => (T)str.Deserialize();

    public static T Deserialize_Path<T>(this string path) =>
        File.ReadAllText(path).Deserialize<T>();

    public static byte[] Encode(this object obj) => Encoding.UTF8.GetBytes(obj.Serialize());

    public static T Decode<T>(this byte[] packet) =>
        (T)Encoding.UTF8.GetString(packet).Deserialize();

    public static T Clone<T>(this T obj) => (T)obj!.Serialize().Deserialize();

    public static T[] Clone<T>(this List<T> list) =>
        ((JArray)list.ToArray().Serialize().Deserialize()).ToObject<T[]>();
}
