namespace Core_Godot_Multiplayer;

public static class Multiplayer_Data_Extensions
{
    extension(Network_Data data)
    {
        public bool Is_Host => data.Has_Child<Host_Data>();

        public async Task Poll_Message()
        {
            if (!data.Is_Connected())
                return;
            data.Net_Peer.Poll();
            while (data.Net_Peer.GetAvailablePacketCount() > 0)
            {
                var cmd = data.Net_Peer.GetPacket().Decode<Net_Command>();
                cmd.Data = data;
                cmd.Is_Recived = true;
                await Command_Send_Extensions.Send(cmd);
            }
        }

        public Task Sync(Data sync_data) => new Sync_Command(data, sync_data).Send_Net();

        public bool Is_Connected() =>
            data != null
            && data.Net_Peer != null
            && data.Net_Peer.GetConnectionStatus() != MultiplayerPeer.ConnectionStatus.Disconnected;
    }
}
