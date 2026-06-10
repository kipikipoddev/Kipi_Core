namespace Core_Godot;

[GlobalClass]
[Tool]
public partial class Curve_Segment_Resource : Data_Resource
{
    [Export]
    public Curve Curve;

    [Export]
    public float Time = 1;

    [Export]
    public bool Is_Once = false;

    [Export]
    public Target_Resource Target;

    [Export]
    public string Name;

    protected override Data Get_Data(object[] args) =>
        base.Get_Data(args).Add(Is_Once ? new Only_Once_Data() : null).Add(Target.Map());
}
