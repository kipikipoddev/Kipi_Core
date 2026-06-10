namespace Core_Godot_Multiplayer;

[Valid_Parent<Connect_Data>]
[Valid_Parent<Network_Data>]
public record Create_Room_Data(
    [Not_Empty] string Name,
    string Password,
    [Is_Positive] int Max_Clients,
    bool Is_Public,
    bool Is_Server
) : Data;
