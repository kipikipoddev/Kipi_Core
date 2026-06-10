namespace Core_Godot;

public static class Start_Animation_Command_Handler
{
    [Handler]
    public static async Task Handle(Start_Animation_Command cmd)
    {
        var animation = cmd.Animation;
        animation.Init();
        animation.Delta_Func = delta => Run(animation, animation.Speed * (float)cmd.Speed, delta);
        await animation.Semaphore.WaitAsync();
    }

    private static void Init(this Animation_Data animation)
    {
        animation.Add(animation.All_Children<Node_Animations_Data>().ToArray());
        animation.Children<Node_Animations_Data>().Action(Init);
    }

    private static void Init(this Node_Animations_Data d)
    {
        d.Segment = null;
        d.Is_Done = false;
        d.All_Children<Only_Once_Data>().Action(d => d.Is_Occured = false);
        d.Node.Material = d.ChildOrDefault<Shader_Material_Data>()?.Material ?? d.Node.Material;
    }

    private static void Run(Animation_Data animation, float speed, float delta)
    {
        foreach (var pro in animation.Children<Node_Animations_Data>().Where(c => !c.Is_Done))
            new Run_Node_Animation_Command(pro, delta, speed).Send_Sync();
        if (animation.Is_Done())
            animation.Semaphore.Release();
    }

    private static bool Is_Done(this Animation_Data animation) =>
        !animation.Is_Loop && animation.Children<Node_Animations_Data>().All(d => d.Is_Done);
}
