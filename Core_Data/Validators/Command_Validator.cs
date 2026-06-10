using System.Reflection;

namespace Core_Data;

public static class Command_Validator
{
    [Validator(Handler_Order.First)]
    public static bool Validate(Command cmd)
    {
        var properties = cmd.GetType().GetProperties();
        return Get_Parameters(cmd).All(par_att => Is_Valid(cmd, par_att, properties));
    }

    private static bool Is_Valid(
        Command cmd,
        (ParameterInfo, Validation_Attribute) par_att,
        PropertyInfo[] properties
    ) => Is_Valid(par_att.Item1.Get_Same(properties).GetValue(cmd), par_att.Item2);

    private static bool Is_Valid(object? value, Validation_Attribute att)
    {
        if (att is Not_NullAttribute)
            return value != null;
        if (att is Not_EmptyAttribute)
            return !string.IsNullOrEmpty(value?.ToString());
        if (att is Is_PositiveAttribute)
            return Convert.ToInt32(value) > 0;
        if (att is In_RangeAttribute range)
        {
            var value_int = Convert.ToInt32(value);
            return value_int >= range.From && value_int <= range.To;
        }
        return true;
    }

    private static IEnumerable<(ParameterInfo, Validation_Attribute)> Get_Parameters(Command cmd) =>
        cmd.GetType()
            .GetConstructors()
            .First()
            .GetParameters()
            .Select(p => (p, p.GetCustomAttribute<Validation_Attribute>()))
            .Where(v => v.Item2 != null)!;

    private static PropertyInfo Get_Same(this ParameterInfo param, PropertyInfo[] props) =>
        props.First(prop => prop.Name.Equals(param.Name));
}
