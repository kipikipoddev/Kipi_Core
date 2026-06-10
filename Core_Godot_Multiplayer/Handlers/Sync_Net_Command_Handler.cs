namespace Core_Godot_Multiplayer;

public static class Sync_Net_Command_Handler
{
    [Handler]
    public static void Handle(Sync_Command cmd) => new Sync_Data_Event(cmd.Synced_Data);
}
