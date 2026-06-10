namespace Core_Godot_Multiplayer;

public interface IMultiplayer_Peer
{
    event Action<long> PeerDisconnected;
    event Action<long> PeerConnected;
    void Close();
    Error CreateServer(int port, int max_clients);
    void DisconnectPeer(long peer_id);
    int GetUniqueId();
    void Poll();
    int GetAvailablePacketCount();
    byte[] GetPacket();
    MultiplayerPeer.ConnectionStatus GetConnectionStatus();
    Error CreateClient(string ip, int port);
    void SetTargetPeer(long reciver);
    void PutPacket(byte[] bytes);

    bool Is_Connected() => GetConnectionStatus() is MultiplayerPeer.ConnectionStatus.Connected;
}
