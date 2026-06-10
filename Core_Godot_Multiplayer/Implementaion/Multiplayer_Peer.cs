namespace Core_Godot_Multiplayer;

public class Multiplayer_Peer : IMultiplayer_Peer
{
    private readonly ENetMultiplayerPeer peer = new();

    public event Action<long> PeerConnected
    {
        add => peer.PeerConnected += (peerId) => value(peerId);
        remove { }
    }

    public event Action<long> PeerDisconnected
    {
        add => peer.PeerDisconnected += (peerId) => value(peerId);
        remove { }
    }

    public void Close() => peer.Close();

    public Error CreateServer(int port, int max_clients) => peer.CreateServer(port, max_clients);

    public void DisconnectPeer(long peer_id) => peer.DisconnectPeer((int)peer_id, true);

    public int GetUniqueId() => peer.GetUniqueId();

    public void Poll() => peer.Poll();

    public int GetAvailablePacketCount() => peer.GetAvailablePacketCount();

    public byte[] GetPacket() => peer.GetPacket();

    public MultiplayerPeer.ConnectionStatus GetConnectionStatus() => peer.GetConnectionStatus();

    public Error CreateClient(string ip, int port) => peer.CreateClient(ip, port);

    public void SetTargetPeer(long reciver) => peer.SetTargetPeer((int)reciver);

    public void PutPacket(byte[] bytes) => peer.PutPacket(bytes);
}
