namespace Core_Data_Tests;

public record Test_Command(Test_Data Data) : Command;

public record Test_Parent_Command(Test_Data Data) : Test_Command(Data);

public record Test_Validation_Command(Test_Data Data, int Number) : Command;

public record Test_Parameter_Validation_Command(
    [Not_Null] Test_Data Data,
    [Is_Positive] int Number,
    [Not_Empty] string Str,
    [In_Range(1, 3)] int Range
) : Command;
