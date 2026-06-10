namespace Core_Godot;

public static class Next_Segmnent_Command_Handler
{
    [Handler]
    public static void Handle(Next_Segmnent_Command cmd)
    {
        var data = cmd.Data;
        data.Time = 0;
        data.Set_Next_segment();
        data.Check_Segement();
        data.Start = data.Get_Value();
        data.Target = data.Get_Target();
    }

    private static void Set_Next_segment(this Node_Animations_Data data)
    {
        data.Segment?.ChildOrDefault<Only_Once_Data>()?.Is_Occured = true;
        do
        {
            data.Segment = data.Children<Curve_Segment_Data>().Get_After(data.Segment);
        } while (data.Is_Once());
    }

    private static void Check_Segement(this Node_Animations_Data data)
    {
        if (data.Segment == null)
        {
            if (data.Parent<Animation_Data>().Is_Loop)
                data.Set_Next_segment();
            else
                data.Is_Done = true;
        }
    }

    private static object Get_Target(this Node_Animations_Data data) =>
        data.Segment?.Child<Target_Data>().Get_Target(data.Start);

    private static object Get_Target(this Target_Data data, object start) =>
        data.Is_Delta ? start.Add_Value(data.Target) : data.Target;

    private static bool Is_Once(this Node_Animations_Data data) =>
        data.Segment?.ChildOrDefault<Only_Once_Data>()?.Is_Occured ?? false;
}
