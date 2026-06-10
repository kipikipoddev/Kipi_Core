namespace Core_Godot_Multiplayer;

public record Join_Room_Request([Not_Null] string Name, string Password) : Request;
