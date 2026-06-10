namespace Core_Data;

public class Typed_Attribute(Type type) : Attribute
{
    public Type Type { get; } = type;
}
