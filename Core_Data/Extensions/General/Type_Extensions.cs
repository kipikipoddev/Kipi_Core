using System.Reflection;

namespace Core_Data;

public static class Type_Extensions
{
    extension(Type type)
    {
        public MethodInfo[] Get_Methods_With_Attribute(
            Type att_type,
            Func<MethodInfo, int>? order = null
        )
        {
            var method = type.Get_Methods_With_Attribute_P;
            return method.Cache(att_type, order);
        }

        public Type[] Get_Types_of_Attribute(Type att_type)
        {
            var func = type.Get_Types_of_Attribute_P;
            return func.Cache(att_type);
        }

        public IEnumerable<FieldInfo> Get_Fields() =>
            type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic);

        private MethodInfo[] Get_Methods_With_Attribute_P(
            Type att_type,
            Func<MethodInfo, int>? order
        ) =>
            Assembly_Extensions
                .Get_Methods()
                .Where(m => m.Has_Attribute(att_type) && m.Has_Parameter(type))
                .OrderBy(m => order?.Invoke(m) ?? 0)
                .ToArray();

        private Type[] Get_Types_of_Attribute_P(Type att_type) =>
            type.GetCustomAttributes(att_type)
                .Select_Not_Null(t => (t as Typed_Attribute)?.Type)
                .ToArray()!;
    }
}
