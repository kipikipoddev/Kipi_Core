namespace Core_Data;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class Valid_ParentAttribute<T>() : Typed_Attribute(typeof(T))
    where T : Data;
