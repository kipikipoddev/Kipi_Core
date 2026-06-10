namespace Core_Godot_Multiplayer;

public record Sync_Command(Network_Data Data, Data Synced_Data)
    : Net_Command(Data, Net_Type.To_All);
