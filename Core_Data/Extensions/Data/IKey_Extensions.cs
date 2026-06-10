namespace Core_Data;

public static class IKey_Extensions
{
    extension(Data data)
    {
        public TChild Child<TChild>(object key)
            where TChild : Data, IKeyed => data.ChildOrDefault<TChild>(key)!;

        public TChild? ChildOrDefault<TChild>(object key)
            where TChild : Data, IKeyed => data.Children<TChild>(key).FirstOrDefault();

        public bool Has_Child<TChild>(object key)
            where TChild : Data, IKeyed => data.ChildOrDefault<TChild>(key) != null;

        public IEnumerable<TChild> Children<TChild>(object key)
            where TChild : Data, IKeyed => data.Children<TChild>().Where(c => c.Key.Equals(key));
    }
}
