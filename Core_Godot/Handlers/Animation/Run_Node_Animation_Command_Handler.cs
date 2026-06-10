namespace Core_Godot;

public static class Run_Node_Animation_Command_Handler
{
    [IgnoreLog]
    [Handler]
    public static void Handle(Run_Node_Animation_Command cmd)
    {
        var data = cmd.Data;

        if (data.Segment == null)
            data.Next_Segment();

        data.Time += (float)cmd.Delta * (float)cmd.Speed;
        data.Handle_Curve();
    }

    private static void Handle_Curve(this Node_Animations_Data data)
    {
        var max_domain = data.Segment.Curve.MaxDomain;
        var offset = data.Time / data.Segment.Time * max_domain;
        var weight = data.Segment.Curve.Sample(offset);
        var value = weight.Lerp(data.Start, data.Target);
        data.Set_Value(value);
        if (offset >= max_domain)
            data.Next_Segment();
    }

    private static void Next_Segment(this Node_Animations_Data data) =>
        new Next_Segmnent_Command(data).Send_Sync();
}
