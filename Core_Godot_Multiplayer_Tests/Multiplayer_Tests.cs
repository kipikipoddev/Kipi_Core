using Core_Data;
using Godot;
using Moq;

namespace Core_Godot_Multiplayer_Tests;

public class Multiplayer_Tests : Test_Base<Network_Data>
{
    protected readonly string Password = nameof(Password);
    private Mock<IMultiplayer_Peer> mock;

    public override void Setup()
    {
        typeof(Network_Data).Assembly.Add();
        mock = new Mock<IMultiplayer_Peer>();
        mock.Setup(m => m.GetConnectionStatus())
            .Returns(MultiplayerPeer.ConnectionStatus.Connected);
        mock.Setup(m => m.PutPacket(It.IsAny<byte[]>()))
            .Callback<byte[]>(b => Add_Subject(b.Decode<Net_Command>()));
        Godot_Instance.Network_Getter = () => mock.Object;

        new Room_Config_Data()
        {
            Server_Address = Name,
            Max_Clients = Two,
            Server_Password = Password,
            Server_Port = One,
            Room_Ports_Range = [One, Two],
        }.Save();

        base.Setup();
    }

    protected void Send(Request request)
    {
        Subject = request.Send<Network_Data>();
        mock.Raise(m => m.PeerConnected += null, 1L);
    }
}
