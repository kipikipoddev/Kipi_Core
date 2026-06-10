namespace Core_Godot_Multiplayer;

public record Client_Disconnect_Command(Network_Data Data, long Peer_Id) : Command;
