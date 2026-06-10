namespace Core_Data;

public abstract record Enum_Data<T> : Value_Data<T>
    where T : Enum
{
    public int Max { get; private set; }

    public Enum_Data(T value = default)
        : base()
    {
        Max = Enum.GetValues(typeof(T)).Length - 1;
        Value = value;
    }

    public override T Value
    {
        get;
        set
        {
            int num_value = Math.Clamp(Convert.ToInt32(value), 0, Max);
            field = (T)Enum.ToObject(typeof(T), num_value);
        }
    }
}
