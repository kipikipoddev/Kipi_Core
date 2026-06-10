namespace Core_Godot;

[GlobalClass]
[Tool]
public partial class Property_Animation_Resource : Nodes_Animation_Resource
{
    [Export]
    public string Property;

    protected override Data Get_Data(Node2D node) =>
        base.Get_Data(node).Add(new Property_Data(node.Get_Property(Property)));
}
