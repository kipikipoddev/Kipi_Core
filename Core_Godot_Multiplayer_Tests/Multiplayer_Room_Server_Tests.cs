using Core_Data;

namespace Core_Godot_Multiplayer_Tests;

public class Multiplayer_Room_Server_Tests : Multiplayer_Tests
{
    public override void Setup()
    {
        base.Setup();
        Send(new Start_Room_Server_Request());
        Send_Connect(new Create_Room_Data(Name, Password, Two));
    }

    [TestCase(Name)]
    [TestCase(Name + Name)]
    public void Test_Connect_Command_With_Create_Room(string name) =>
        Send_Connect(new Create_Room_Data(name, Password, Two));

    [Test]
    public void Test_Connect_Command_With_Get_Lobby() => Send_Connect(new Get_Lobby_Data());

    [Test]
    public void Test_Connect_Command_With_Join_Room() =>
        Send_Connect(new Join_Room_Data(Name, Password));

    private void Send_Connect(params Data[] data) =>
        new Connect_Command(Subject, new Connect_Data(Password).Add(data)).Send();
}
