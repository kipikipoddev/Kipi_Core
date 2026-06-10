using System.Reflection;

namespace Core_Godot;

public static class Node_Populate_Extension
{
    public static void Populate_Fields(this Node control)
    {
        foreach (var field in control.GetType().Get_Fields())
        {
            try
            {
                if (Is_Godot_Field(field.FieldType))
                    Populate_Field(control, field);
            }
            catch (Exception) { }
        }
    }

    private static bool Is_Godot_Field(Type type) =>
        type.FullName.StartsWith("Godot")
        || type.IsSubclassOf(typeof(Control))
        || type.IsSubclassOf(typeof(Node2D))
        || (type.IsArray && Is_Godot_Field(type.GetElementType()));

    private static void Populate_Field(Node control, FieldInfo field)
    {
        var value = field.FieldType.IsArray
            ? control.Get_Array_Value(field)
            : control.Get_Value(field);
        if (value != null)
            field.SetValue(control, value);
    }

    private static object Get_Array_Value(this Node control, FieldInfo field) =>
        Get_List(control, field).Convert_Array(field.FieldType.GetElementType());

    private static List<Node> Get_List(Node control, FieldInfo field)
    {
        var list = new List<Node>();
        var index = 0;
        Node value;
        do
        {
            value = control.Get_Value(field, $"_{++index}");
            if (value != null)
                list.Add(value);
        } while (value != null);
        return list;
    }

    private static Node Get_Value(this Node control, FieldInfo field, string subfix = "")
    {
        var name = field.Name.To_Upper() + subfix;
        return control.GetNodeOrNull(name) ?? control.GetNodeOrNull("%" + name);
    }
}
