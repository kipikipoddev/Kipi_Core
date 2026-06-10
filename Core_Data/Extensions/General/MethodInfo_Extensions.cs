using System.Reflection;

namespace Core_Data;

public static class MethodInfo_Extensions
{
    extension(MethodInfo method)
    {
        public bool Has_Attribute(Type type) => method.GetCustomAttribute(type) != null;

        public bool Has_Parameter(Type type) =>
            method.GetParameters().FirstOrDefault()?.ParameterType.IsAssignableFrom(type) ?? false;

        public string Name() => method.DeclaringType!.FullName + "." + method.Name;

        public bool Has_Attribute<T>()
            where T : Attribute => method.GetCustomAttribute<T>() != null;
    }
}
