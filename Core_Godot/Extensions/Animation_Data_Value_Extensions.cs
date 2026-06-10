using System.Reflection;

namespace Core_Godot;

public static class Animation_Data_Value_Extensions
{
    extension(Node_Animations_Data data)
    {
        public object Get_Value() => data.Get_Property_Value() ?? data.Get_Shader();

        public void Set_Value(object value)
        {
            data.Set_Property(value);
            data.Set_Shader(value);
        }

        private object Get_Property_Value() => data.Get_Property()?.GetValue(data.Node);

        private void Set_Property(object value) => data.Get_Property()?.SetValue(data.Node, value);

        private PropertyInfo Get_Property() => data.ChildOrDefault<Property_Data>()?.Property;

        private Variant Get_Shader() =>
            (float)(data.Node.Material as ShaderMaterial).GetShaderParameter(data.Get_Paramter());

        private void Set_Shader(object value) =>
            (data.Node.Material as ShaderMaterial)?.SetShaderParameter(
                data.Get_Paramter(),
                (float)value
            );

        private string Get_Paramter() => data.Child<Shader_Material_Data>().Paramter;
    }
}
