namespace Core_Godot_Multiplayer;

public static class Godot_Instance
{
    public static Func<IMultiplayer_Peer> Network_Getter { get; set; } =
        () => new Multiplayer_Peer();
}
