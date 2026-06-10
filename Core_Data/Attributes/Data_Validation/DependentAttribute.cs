namespace Core_Data;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class DependentAttribute<T>() : Typed_Attribute(typeof(T))
    where T : Data;
