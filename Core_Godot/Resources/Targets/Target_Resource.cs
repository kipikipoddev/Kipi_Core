namespace Core_Godot;

[GlobalClass]
[Tool]
public partial class Target_Resource : Data_Resource
{
    [Export]
    public bool Is_Delta;

    protected override Type Get_Mapped_Type() => typeof(Target_Data);
}
