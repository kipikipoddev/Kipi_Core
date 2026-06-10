namespace Core_Godot;

public static class Scenes_Extensions
{
    private static readonly string Scene_Path = "res://Scenes/{0}/{0}.tscn";

    public static TScene To_Scene<TData, TScene>(this TData data)
        where TData : Data
        where TScene : Base_Scene<TData>
    {
        var path = string.Format(Scene_Path, typeof(TScene).Name);
        var packed_scene = (PackedScene)ResourceLoader.Load(path);
        var scene = packed_scene.Instantiate() as TScene;
        scene.Data = data;
        return scene;
    }

    public static void Remove_Children<T>(this Node node)
        where T : Node => node.GetChildren().OfType<T>().Action(c => Remove(node, c));

    public static void Remove_All_Children(this Node node) =>
        node.GetChildren().Action(c => Remove(node, c));

    private static void Remove(Node node, Node child)
    {
        node.RemoveChild(child);
        child.QueueFree();
    }
}
