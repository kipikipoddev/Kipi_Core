namespace Core_Godot_Multiplayer;

public static class Client_Disconnect_Command_Handler
{
    [Handler]
    public static void Handle(Client_Disconnect_Command cmd) =>
        cmd.Data.Child<Host_Data>().Peers.Remove(cmd.Peer_Id);
}
