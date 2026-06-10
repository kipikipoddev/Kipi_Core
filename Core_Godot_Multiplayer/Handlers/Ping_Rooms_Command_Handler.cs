using System.Threading;

namespace Core_Godot_Multiplayer;

public static class Ping_Rooms_Command_Handler
{
    [Handler]
    public static void Handle(Ping_Rooms_Command cmd)
    {
        foreach (var room in cmd.Data.Get_Rooms())
        {
            var network = Godot_Instance.Network_Getter();
            var error = network.CreateClient(room.Ip, room.Port);
            if (error is not Error.Ok)
                room.Remove_Self();
            else
            {
                var tries = 5;
                while (!network.Is_Connected() && tries > 0)
                {
                    network.Poll();
                    Thread.Sleep(10);
                    tries--;
                }
                if (network.Is_Connected())
                    network.Close();
                else
                    room.Remove_Self();
            }
        }
    }

    private static Room_Data[] Get_Rooms(this Network_Data data) =>
        data.Child<Room_Server_Data>().Children<Room_Data>().ToArray();
}
