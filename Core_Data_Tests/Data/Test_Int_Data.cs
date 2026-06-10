namespace Core_Data_Tests;

public record Test_Int_Data(int Value = 1) : Int_Data(Value)
{
    public int Test_Value;
}
