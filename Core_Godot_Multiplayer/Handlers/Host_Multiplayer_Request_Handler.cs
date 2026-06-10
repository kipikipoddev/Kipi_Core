namespace Core_Godot_Multiplayer;

public static class Host_Multiplayer_Request_Handler
{
    [Handler]
    public static Network_Data Handle(Host_Multiplayer_Request req)
    {
        var data = new Network_Data().Add(new Host_Data(req.Password));
        var error = data.Net_Peer.CreateServer(req.Port, req.Max_Clients);
        if (error != Error.Ok)
            throw new Network_Exception(Network_Erros.Cant_Host, error);

        data.Net_Peer.PeerDisconnected += (p) => new Client_Disconnect_Command(data, p).Send_Sync();
        return data;
    }
}
