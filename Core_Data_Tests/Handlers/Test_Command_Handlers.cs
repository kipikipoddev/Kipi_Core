namespace Core_Data_Tests;

public static class Test_Command_Handlers
{
    [Handler(Handler_Order.First)]
    public static void First_Handler(Test_Command cmd) => cmd.Data.Add_Message();

    [Handler(Handler_Order.Before)]
    public static void Before_Handler(Test_Command cmd) => cmd.Data.Add_Message();

    [Handler(Handler_Order.After)]
    public static void After_Handler(Test_Command cmd) => cmd.Data.Add_Message();

    [Handler(Handler_Order.Last)]
    public static void Last_Handler(Test_Command cmd) => cmd.Data.Add_Message();

    [Handler]
    public static void Data_Handler(Test_Command cmd) => cmd.Data.Add_Message();

    [Handler]
    public static void Test_Command_Handler(Test_Command cmd) => cmd.Data.Add_Message();

    [Handler]
    public static async Task Async_Handler(Test_Command cmd) => cmd.Data.Add_Message();
}
