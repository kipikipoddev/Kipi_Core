namespace Core_Data;

public class In_RangeAttribute(int from, int to) : Validation_Attribute
{
    public int From { get; } = from;
    public int To { get; } = to;
}
