namespace Core_Godot_Multiplayer;

public static class Connect_Command_Handler
{
    [Handler]
    public static void Handle(Connect_Command cmd)
    {
        var host_data = cmd.Data.Child<Host_Data>();
        if (!string.IsNullOrEmpty(host_data.Password) && cmd.Connect.Password != host_data.Password)
        {
            cmd.Data.Net_Peer.DisconnectPeer(cmd.Sender_Id);
            return;
        }
        cmd.Is_Auth = true;
        host_data.Peers.Add(cmd.Sender_Id);
        var connected = new Connected_Data(cmd.Sender_Id);
        Handle_Server(cmd, connected);
        new Connected_Command(cmd.Data, connected).Send_Net();
    }

    private static void Handle_Server(Connect_Command cmd, Connected_Data connected)
    {
        var server = cmd.Data.ChildOrDefault<Room_Server_Data>();
        if (server == null)
            return;
        connected
            .Clone(server.Add_Child(cmd.Get_Room_Data(server)))
            .Clone(cmd.Handle_Join_Room(server))
            .Clone(cmd.Handle_Lobby(server));
    }

    private static Room_Data Get_Room_Data(this Connect_Command cmd, Room_Server_Data server)
    {
        var room = cmd.Connect.ChildOrDefault<Create_Room_Data>();
        if (room == null)
            return null;
        if (server.Has_Child<Room_Data>(room.Name))
            return null;
        return Get_Room_Data(room, new Room_Config_Data().Load_If_Exist());
    }

    private static Room_Data Get_Room_Data(Create_Room_Data room, Room_Config_Data config) =>
        new(
            room.Name,
            room.Is_Server ? config.Server_Address : "127.0.0.1",
            config.Room_Ports_Range.Random_Range(),
            room.Is_Public,
            room.Is_Server,
            room.Password
        );

    private static Room_Data Handle_Join_Room(this Connect_Command cmd, Room_Server_Data server) =>
        server.ChildOrDefault<Room_Data>(cmd.Connect.ChildOrDefault<Join_Room_Data>()?.Name);

    private static IEnumerable<Room_Data> Handle_Lobby(
        this Connect_Command cmd,
        Room_Server_Data server
    ) =>
        cmd.Connect.Has_Child<Get_Lobby_Data>()
            ? server.Children<Room_Data>().Where(r => r.Is_Public)
            : [];
}
