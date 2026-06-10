namespace Core_Godot;

[Valid_Parent<Animation_Data>]
public record Node_Animations_Data(Node2D Node) : Data
{
    public float Time { get; set; } = 0;
    public object Start { get; set; }
    public object Target { get; set; }
    public Curve_Segment_Data Segment { get; set; }
    public bool Is_Done { get; set; }
}
