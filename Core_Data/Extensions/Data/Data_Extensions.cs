namespace Core_Data;

public static class Data_Extensions
{
    extension(Data data)
    {
        public Data Add<T>()
            where T : Data => data.Add(Activator.CreateInstance<T>());

        public Data Add_If_Missing<T>()
            where T : Data => data.Has_Child<T>() ? data : data.Add<T>();

        public Data Add_If_Missing(Data child) => data.Has_Child(child) ? data : data.Add(child);

        public T Add_Child<T>(T child)
            where T : Data
        {
            data.Add(child);
            return child;
        }

        public void Remove_Self()
        {
            data.Parent?.Children.Remove(data);
            data.Parent = null;
        }

        public T Child<T>()
            where T : Data => data.Children<T>().First();

        public Data? Child(Type type) => data.Children.FirstOrDefault(type);

        public T? ChildOrDefault<T>()
            where T : Data => data.Children<T>().FirstOrDefault();

        public bool Has_Child<T>() => data.Has_Child(typeof(T));

        public bool No_Child<T>() => !data.Has_Child<T>();

        public bool Has_Child(Type child_type) =>
            data.Children.Any(c => c.GetType().IsAssignableTo(child_type));

        public bool Has_Child(Data child) => data.Has_Child(child.GetType());

        public Data? ChildOrDefault(Type type) =>
            data.Children.FirstOrDefault(c => c.GetType().IsAssignableTo(type));

        public T Parent<T>()
            where T : Data => data is T t ? t : data.Parent!.Parent<T>();

        public IEnumerable<T> Children<T>()
            where T : Data => data.Children.OfType<T>();

        public T[] Children_Array<T>()
            where T : Data => data.Children<T>().ToArray();

        public IEnumerable<T> All_Children<T>()
            where T : Data =>
            data.Children.SelectMany(c => c.All_Children<T>()).Union(data.Children<T>());

        public T Find_Child<T>()
            where T : Data => data.All_Children<T>().First();

        public void Set<T>(T child)
            where T : Data
        {
            data.Remove<T>();
            data.Add(child);
        }

        public void Set(Data child)
        {
            data.Child(child.GetType())?.Remove_Self();
            data.Add(child);
        }

        public void Remove<T>()
            where T : Data => data.Children_Array<T>().Action(c => c.Remove_Self());

        public bool Has_Parent => data.Parent != null;

        public bool Has_Children => data.Children.Count != 0;
    }
}
