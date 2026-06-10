namespace Core_Godot_Multiplayer;

public static class Connected_Command_Create_Room_Handler
{
    [Handler]
    public static async Task Handle(Connected_Command cmd)
    {
        var create_room = cmd.Data.ChildOrDefault<Create_Room_Data>();
        if (create_room == null)
            return;
        new Disconnect_Command(cmd.Data).Send();
        var room = cmd.Connected.ChildOrDefault<Room_Data>();
        new Created_Event(room.Host(create_room).Add(room));
    }

    private static Network_Data Host(this Room_Data room, Create_Room_Data create_room) =>
        new Host_Multiplayer_Request(
            create_room.Password,
            room.Port,
            create_room.Max_Clients
        ).Send<Network_Data>();
}
