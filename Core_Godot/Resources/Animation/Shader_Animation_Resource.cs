namespace Core_Godot;

[GlobalClass]
[Tool]
public partial class Shader_Animation_Resource : Nodes_Animation_Resource
{
    [Export]
    public ShaderMaterial Shader;

    [Export]
    public string Paramter;

    protected override Data Get_Data(Node2D node) =>
        base.Get_Data(node).Add(new Shader_Material_Data(Shader, Paramter));
}
