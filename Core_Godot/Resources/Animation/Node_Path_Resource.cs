namespace Core_Godot;

[GlobalClass]
[Tool]
public partial class Node_Path_Resource : Data_Resource
{
    [Export]
    public string Node_Path { get; set; }

    public override IEnumerable<Data> Map(params object[] args) => [];
}
