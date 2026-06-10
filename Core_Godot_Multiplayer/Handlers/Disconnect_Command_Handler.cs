namespace Core_Godot_Multiplayer;

public static class Disconnect_Command_Handler
{
    [Handler]
    public static void Handle(Disconnect_Command cmd) => cmd.Data.Net_Peer.Close();
}
