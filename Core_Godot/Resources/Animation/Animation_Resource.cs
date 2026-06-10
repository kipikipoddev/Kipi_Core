namespace Core_Godot;

[GlobalClass]
[Tool]
public partial class Animation_Resource : Named_Resource
{
    [Export]
    public bool Is_Loop { get; set; }

    [Export]
    public float Speed { get; set; }
}
