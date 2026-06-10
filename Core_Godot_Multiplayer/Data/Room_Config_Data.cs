namespace Core_Godot_Multiplayer;

public record Room_Config_Data : Persistance_Data
{
    public override string Folder => "files";

    public string Server_Password;
    public string Server_Address;
    public int Server_Port;
    public int[] Room_Ports_Range;
    public int Max_Clients;
}
