namespace Core_Data;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class Needed_ChildAttribute<T>() : Typed_Attribute(typeof(T))
    where T : Data;
