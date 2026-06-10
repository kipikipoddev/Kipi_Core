namespace Core_Godot;

[Valid_Parent<Curve_Segment_Data>]
public record Target_Data(object Target, bool Is_Delta) : Data;
