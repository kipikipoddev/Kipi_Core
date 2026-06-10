using System.Reflection;

namespace Core_Godot;

[Valid_Parent<Node_Animations_Data>]
public record Property_Data(PropertyInfo Property) : Data;
