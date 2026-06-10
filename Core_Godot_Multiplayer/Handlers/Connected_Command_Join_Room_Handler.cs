namespace Core_Godot_Multiplayer;

public static class Connected_Command_Join_Room_Handler
{
    [Handler]
    public static async Task Handle(Connected_Command cmd)
    {
        var join_room = cmd.Data.ChildOrDefault<Join_Room_Data>();
        if (join_room == null)
            return;
        new Disconnect_Command(cmd.Data).Send();
        var room = cmd.Connected.ChildOrDefault<Room_Data>();
        new Joined_Event(room.Join(join_room).Add(room));
    }

    private static Network_Data Join(this Room_Data room, Join_Room_Data join) =>
        new Join_Multiplayer_Request(
            room.Ip,
            room.Port,
            new Connect_Data(join.Password)
        ).Send<Network_Data>();
}
