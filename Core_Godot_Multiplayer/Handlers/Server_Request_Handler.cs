namespace Core_Godot_Multiplayer;

public static class Server_Request_Handler
{
    [Handler]
    public static Network_Data Handle(Join_Room_Request req) =>
        Connect(new Join_Room_Data(req.Name, req.Password));

    [Handler]
    public static Network_Data Handle(Get_Lobby_Request req) => Connect(new Get_Lobby_Data());

    [Handler]
    public static Network_Data Handle(Host_Room_Request req) =>
        Connect(req.Automap_To<Create_Room_Data>());

    private static Network_Data Connect(params Data[] data)
    {
        var config = new Room_Config_Data().Load_If_Exist();
        return new Join_Multiplayer_Request(
            config.Server_Address,
            config.Server_Port,
            new Connect_Data(config.Server_Password).Add(data)
        ).Send<Network_Data>();
    }
}
