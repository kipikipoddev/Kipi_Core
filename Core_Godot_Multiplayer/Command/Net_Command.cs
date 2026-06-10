using Newtonsoft.Json;

namespace Core_Godot_Multiplayer;

public record Net_Command : Command
{
    public Net_Command(
        Network_Data data,
        Net_Type type,
        long? reciver_id = null,
        long? sender_id = null
    )
    {
        Data = data;
        Type = type;
        Reciver_Id = reciver_id ?? 0;
        Sender_Id = sender_id ?? data?.Peer_Id() ?? 0;
    }

    [JsonIgnore]
    public Network_Data Data { get; set; }
    public Net_Type Type { get; }
    public long Sender_Id { get; set; }
    public long Reciver_Id { get; set; }
    public bool Is_Recived { get; set; }
}
