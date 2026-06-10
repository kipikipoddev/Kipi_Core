namespace Core_Godot_Multiplayer;

public record Host_Room_Request(
    [Is_Positive] int Max_Clients,
    [Not_Empty] string Name,
    bool Is_Public,
    bool Is_Server,
    string Password = null
) : Request;
