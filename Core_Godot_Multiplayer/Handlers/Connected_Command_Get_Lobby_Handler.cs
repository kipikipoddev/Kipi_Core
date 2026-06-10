namespace Core_Godot_Multiplayer;

public static class Connected_Command_Get_Lobby_Handler
{
    [Handler]
    public static async Task Handle(Connected_Command cmd)
    {
        var get_lobby = cmd.Data.ChildOrDefault<Get_Lobby_Data>();
        if (get_lobby == null)
            return;
        new Disconnect_Command(cmd.Data).Send();
        new Get_Lobby_Event(cmd.Connected.Children<Room_Data>().ToArray());
    }
}
