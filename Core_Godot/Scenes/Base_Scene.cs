namespace Core_Godot;

public partial class Base_Scene<T> : Node2D, IListener<Update_Event>
    where T : Data
{
    private bool is_ready;
    private bool is_set;

    public override void _Ready()
    {
        is_ready = true;
        this.Populate_Fields();
        if (Data != null && !is_set)
            _Set_And_Ready();
    }

    public T Data
    {
        get;
        set
        {
            field = value;
            if (is_ready && !is_set)
                _Set_And_Ready();
        }
    }

    public override void _ExitTree()
    {
        this.Remove_Listener();
    }

    public void On_Event(Update_Event evnt)
    {
        Update();
    }

    private void _Set_And_Ready()
    {
        is_set = true;
        this.Add_Listener();
        Set_And_Ready();
        Update();
    }

    protected virtual void Set_And_Ready() { }

    protected virtual void Update() { }
}
