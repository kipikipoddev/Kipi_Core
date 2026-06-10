namespace Core_Godot_Multiplayer;

[Valid_Parent<Network_Data>]
public record Host_Data(string Password) : Data
{
    public List<long> Peers { get; } = [];
}
