namespace Core_Data;

public static class Data_Generic_Extensions
{
    extension<T>(T parent)
        where T : Data
    {
        public T Add(Data? data)
        {
            if (data == null || parent.Children.Contains(data))
                return parent;
            parent.Validate(data);
            data.Remove_Self();
            data.Parent = parent;
            parent.Children.Add(data);
            return parent;
        }

        public T Add(IEnumerable<Data> datas)
        {
            foreach (var data in datas.ToArray())
                parent.Add(data);
            return parent;
        }

        public T Set_Parents()
        {
            foreach (var child in parent.Children)
            {
                child.Parent = parent;
                child.Set_Parents();
            }
            return parent;
        }
    }
}
