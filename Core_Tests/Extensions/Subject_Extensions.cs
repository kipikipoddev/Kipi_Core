using System.Diagnostics;

namespace Core_Tests;

public static class Subject_Extensions
{
    public static void Add_Message(this Data data, object message) =>
        data.Add(new Message_Data($"{Get_Method_Name()} ({message.Serialize()})"));

    public static void Add_Message(this Data data) => data.Add(new Message_Data(Get_Method_Name()));

    public static void Assert_Has_Message(this Data data) =>
        data.Has_Child<Message_Data>().Assert_True();

    public static void Assert_No_Message(this Data data) =>
        data.Has_Child<Message_Data>().Assert_False();

    private static string Get_Method_Name()
    {
        var frame = Get_Frame(3);
        return frame.Equals("MoveNext") ? Get_Frame(5) : frame;
    }

    private static string Get_Frame(int frame) =>
        new StackTrace().GetFrame(frame)!.GetMethod()!.Name;
}
