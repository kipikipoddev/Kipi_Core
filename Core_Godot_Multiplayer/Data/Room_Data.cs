namespace Core_Godot_Multiplayer;

[Valid_Parent<Room_Server_Data>]
[Valid_Parent<Connected_Data>]
[Valid_Parent<Network_Data>]
public record Room_Data(
    [Not_Empty] string Name,
    [Not_Empty] string Ip,
    [Is_Positive] int Port,
    bool Is_Public,
    bool Is_Server,
    string Password
) : Data, IKeyed
{
    object IKeyed.Key => Name;
}
