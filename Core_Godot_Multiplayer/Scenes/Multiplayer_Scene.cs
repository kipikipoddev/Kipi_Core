using Core_Game;
using Core_Godot;

namespace Core_Godot_Multiplayer;

public partial class Multiplayer_Scene
    : Base_Scene<Network_Data>,
        IListener<Sync_Data_Event>,
        IListener<Disconnected_Event>,
        IListener<Created_Event>,
        IListener<Joined_Event>
{
    public override void _Ready()
    {
        typeof(Update_Event).Assembly.Add();
        typeof(Multiplayer_Scene).Assembly.Add();
        GetType().Assembly.Add();

        this.Add_Listener<Sync_Data_Event>();
        this.Add_Listener<Disconnected_Event>();
        this.Add_Listener<Created_Event>();
        this.Add_Listener<Joined_Event>();
        base._Ready();
        Update();
    }

    public override void _Process(double delta) => Data?.Poll_Message();

    public virtual void On_Event(Sync_Data_Event e)
    {
        Data.Set(e.Data);
        Update();
    }

    public virtual void On_Event(Disconnected_Event e)
    {
        Data = null;
        Update();
    }

    protected virtual void Disconnect()
    {
        new Disconnect_Command(Data).Send();
        Data = null;
        Update();
    }

    public virtual void On_Event(Created_Event e)
    {
        Data = e.Data;
        Update();
    }

    public virtual void On_Event(Joined_Event e)
    {
        Data = e.Data;
        Update();
    }
}
