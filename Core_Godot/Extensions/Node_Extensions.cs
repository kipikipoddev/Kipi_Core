using System.Reflection;

namespace Core_Godot;

public static class Node_Extensions
{
    extension(Node node)
    {
        public PropertyInfo Get_Property(string property_name) =>
            node.GetType().GetProperties().First(p => p.Name == property_name);

        public void Set_Disable(bool value)
        {
            var properties = node.GetType().GetProperties();
            properties
                .FirstOrDefault(p => p.Name.Equals(nameof(Button.Disabled)))
                ?.SetValue(node, value);
            properties
                .FirstOrDefault(p => p.Name.Equals(nameof(TextEdit.Editable)))
                ?.SetValue(node, !value);
            foreach (var child in node.GetChildren())
                child.Set_Disable(value);
        }
    }
}
