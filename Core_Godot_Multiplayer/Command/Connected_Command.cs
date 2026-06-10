namespace Core_Godot_Multiplayer;

public record Connected_Command(Network_Data Data, Connected_Data Connected)
    : Net_Command(Data, Net_Type.To_Client, Connected.Peer_Id);
