using Newtonsoft.Json;

namespace Core_Godot_Multiplayer;

public record Network_Data : Data
{
    [JsonIgnore]
    public IMultiplayer_Peer Net_Peer { get; } = Godot_Instance.Network_Getter();

    public int Peer_Id() => this.Is_Connected() ? Net_Peer.GetUniqueId() : 0;
}
