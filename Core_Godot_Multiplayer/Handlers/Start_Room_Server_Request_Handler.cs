namespace Core_Godot_Multiplayer;

public static class Start_Room_Server_Request_Handler
{
    [Handler]
    public static Network_Data Handle(Start_Room_Server_Request req)
    {
        var config = new Room_Config_Data().Load_If_Exist();
        var data = new Network_Data()
            .Add(new Host_Data(config.Server_Password))
            .Add(new Room_Server_Data());
        data.Net_Peer.CreateServer(config.Server_Port, config.Max_Clients);
        return data;
    }
}
