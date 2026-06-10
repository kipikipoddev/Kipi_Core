namespace Core_Data;

[AttributeUsage(AttributeTargets.Method)]
public class ValidatorAttribute(Handler_Order order = Handler_Order.Normal) : Attribute
{
    public Handler_Order Order { get; } = order;
}
