namespace Core_Godot_Multiplayer;

public static class Net_Command_Extensions
{
    extension(Net_Command cmd)
    {
        public async Task Send_Net()
        {
            if (cmd.Data.Is_Connected())
                cmd.Send_On_Net();

            if (cmd.Type != Net_Type.To_Client && cmd.Data.Is_Host)
                await cmd.Send();
        }

        private void Send_On_Net()
        {
            foreach (var reciver in cmd.Get_Recivers())
            {
                try
                {
                    if (reciver != 0)
                        cmd.Data.Net_Peer.SetTargetPeer(reciver);
                    cmd.Data.Net_Peer.PutPacket(cmd.Encode());
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }

        private List<long> Get_Recivers() =>
            cmd.Type switch
            {
                Net_Type.To_Host => cmd.Data.Is_Host ? [] : [0],
                Net_Type.To_Client => [cmd.Reciver_Id],
                Net_Type.To_All => cmd.Data.Child<Host_Data>().Peers,
                _ => [],
            };
    }
}
