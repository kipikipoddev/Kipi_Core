namespace Core_Godot;

[Valid_Parent<Node_Animations_Data>]
public record Curve_Segment_Data(string Name, Curve Curve, float Time) : Data;
