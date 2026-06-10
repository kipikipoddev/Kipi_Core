namespace Core_Data_Tests;

public static class Test_Validation_Command_Validators
{
    [Validator(Handler_Order.Last)]
    public static bool Positive_Validation(Test_Validation_Command cmd)
    {
        cmd.Data.Add_Message();
        return cmd.Number >= 0;
    }

    [Validator]
    public static bool Not_Zero_Validation(Test_Validation_Command cmd)
    {
        cmd.Data.Add_Message();
        return cmd.Number != 0;
    }

    [Validator]
    public static bool Positive_Data_Validation(Test_Data data, int number)
    {
        data.Add_Message();
        return number >= 0;
    }
}
