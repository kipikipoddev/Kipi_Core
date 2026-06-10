namespace Core_Godot;

[Valid_Parent<Node_Animations_Data>]
public record Shader_Material_Data(ShaderMaterial Material, string Paramter) : Data;
