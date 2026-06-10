namespace Core_Data_Tests;

public static class Test_Parent_Command_Handler
{
    [Handler]
    public static void Parent_Cmd_Handler(Test_Parent_Command cmd) => cmd.Data.Add_Message();
}
