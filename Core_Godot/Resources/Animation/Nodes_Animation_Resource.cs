namespace Core_Godot;

[GlobalClass]
[Tool]
public partial class Nodes_Animation_Resource : Datas_Resource
{
    protected override IEnumerable<Data> Get_Datas(object[] args) =>
        Get_Nodes_Paths().Select(path => Get_Data(Get_Node(args[0], path)));

    private static Node2D Get_Node(object arg, string path) =>
        (arg as Node2D).GetNode<Node2D>(path);

    protected virtual IEnumerable<string> Get_Nodes_Paths() =>
        Resources.OfType<Node_Path_Resource>().Select(n => n.Node_Path.Replace('\\', '/'));

    protected virtual Data Get_Data(Node2D node) => new Node_Animations_Data(node);
}
