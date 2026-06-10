using Godot;

namespace Core_Godot_Multiplayer_Tests;

public class Multiplayer_Request_Tests : Multiplayer_Tests
{
    [Test]
    public void Test_Get_Lobby_Request() => Send(new Get_Lobby_Request());

    [Test]
    public void Test_Host_Multiplayer_Request() =>
        Send(new Host_Multiplayer_Request(Password, One, Two));

    [Test]
    public void Test_Host_Room_Request() => Send(new Host_Room_Request(Two, Name, true, Password));

    [Test]
    public void Test_Join_Multiplayer_Request() =>
        Send(new Join_Multiplayer_Request(nameof(IP), One, new Connect_Data(Password)));

    [Test]
    public void Test_Join_Room_Request() => Send(new Join_Room_Request(Name, Password));

    [Test]
    public void Test_Start_Room_Server_Request() => Send(new Start_Room_Server_Request());
}
