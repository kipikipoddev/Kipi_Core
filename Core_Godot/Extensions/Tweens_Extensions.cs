namespace Core_Godot;

public static class Tweens_Extensions
{
    private const string Position_Property = "position";

    public static Tween Tween_Position(this Node node, Vector2 to_value, double duration) =>
        Tween_Property(node, Position_Property, to_value, duration);

    public static async Task Tween_Position_Async(
        this Node node,
        Vector2 to_value,
        double duration
    ) => await node.ToSignal(node.Tween_Position(to_value, duration), "finished");

    private static Tween Tween_Property(
        Node node,
        string property,
        Variant to_value,
        double duration
    )
    {
        var tween = node.CreateTween();
        tween.TweenProperty(node, property, to_value, duration).SetEase(Tween.EaseType.OutIn);
        return tween;
    }
}
