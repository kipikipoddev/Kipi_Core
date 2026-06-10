namespace Core_Data;

public static class Data_Clone_Extensions
{
    extension<T>(T parent)
        where T : Data
    {
        public T Clone(IEnumerable<Data> children)
        {
            children.Action(c => parent.Clone(c));
            return parent;
        }

        public T Clone(Data child) =>
            child != null ? parent.Add(child.Clone().Set_Parents()) : parent;
    }
}
