namespace Core_Godot_Multiplayer;

public record Join_Multiplayer_Request(
    [Not_Null] string Ip,
    [Is_Positive] int Port,
    [Not_Null] Connect_Data Data
) : Request;
