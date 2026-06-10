namespace Core_Godot_Multiplayer;

public class Network_Exception(Network_Erros error, object arg) : Exception(error.ToString())
{
    public Network_Erros Error { get; } = error;
    public object Arg { get; } = arg;
}
