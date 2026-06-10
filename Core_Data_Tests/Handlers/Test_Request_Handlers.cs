namespace Core_Data_Tests;

public static class Test_Request_Handler
{
    [Handler]
    public static Data Handle(Test_Request req)
    {
        req.Data.Add_Message();
        return new Test_Data();
    }

}
