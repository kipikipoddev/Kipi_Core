namespace Core_Data;

public abstract record Range_Data : Int_Data
{
    public Range_Data(int max, bool start_max)
        : base(0)
    {
        Max = max;
        if (start_max)
            Value = max;
    }

    public int Max
    {
        get;
        set
        {
            field = value;
            Value = Math.Clamp(Value, 0, Max);
        }
    }

    public override int Value
    {
        get;
        set { field = Math.Clamp(value, 0, Max); }
    }
}
