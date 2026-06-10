namespace Core_Godot;

[Valid_Parent<Curve_Segment_Data>]
public record Only_Once_Data : Data
{
    public bool Is_Occured { get; set; }
}
