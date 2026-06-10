namespace Core_Godot_Multiplayer;

public record Connect_Command(Network_Data Data, Connect_Data Connect)
    : Net_Command(Data, Net_Type.To_Host)
{
    public bool Is_Auth;
}
