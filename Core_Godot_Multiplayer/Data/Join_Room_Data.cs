namespace Core_Godot_Multiplayer;

[Valid_Parent<Connect_Data>]
[Valid_Parent<Network_Data>]
public record Join_Room_Data([Not_Empty] string Name, string Password) : Data;
