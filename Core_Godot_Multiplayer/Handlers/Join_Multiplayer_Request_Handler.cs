namespace Core_Godot_Multiplayer;

public static class Join_Multiplayer_Request_Handler
{
    [Handler]
    public static Network_Data Handle(Join_Multiplayer_Request req)
    {
        var data = new Network_Data().Aggregate(req.Data.Children);
        data.Net_Peer.PeerConnected += (p) => new Connect_Command(data, req.Data).Send_Net();
        data.Net_Peer.PeerDisconnected += (p) => new Disconnected_Event();

        var error = data.Net_Peer.CreateClient(req.Ip, req.Port);
        if (error != Error.Ok)
            throw new Network_Exception(Network_Erros.Cant_Join, error);

        return data;
    }
}
