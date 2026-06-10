namespace Core_Godot_Multiplayer;

public record Host_Multiplayer_Request(
    string Password,
    [Is_Positive] int Port,
    [Is_Positive] int Max_Clients
) : Request;
