using Newtonsoft.Json;

namespace Core_Data;

public abstract record Value_Data<T> : Data, IKeyed
    where T : notnull
{
    public virtual T Value { get; set; }

    [JsonIgnore]
    public virtual object Key => Value;

    public Value_Data(T value = default)
    {
        Value = value;
    }
}
