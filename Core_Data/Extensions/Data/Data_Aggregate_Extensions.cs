namespace Core_Data;

public static class Data_Aggregate_Extensions
{
    extension<T>(T parent)
        where T : Data
    {
        public T Aggregate(IEnumerable<Data> children)
        {
            foreach (var child in children.ToArray())
                parent.Aggregate(child);
            return parent;
        }

        public T Aggregate(Data child)
        {
            if (child == null)
                return parent;
            var existing = parent.Get_Existing(child);
            if (existing is IAggregated aggregated)
                aggregated.Aggregate(child);
            if (existing != null)
                existing.Aggregate(child.Children);
            else
                parent.Clone(child);
            return parent;
        }

        public T Deaggregate(IEnumerable<Data> children)
        {
            foreach (var child in children.ToArray())
                parent.Deaggregate(child);
            return parent;
        }

        public T Deaggregate(Data child)
        {
            var existing = parent.Get_Existing(child);
            if (existing != null)
                if (existing is IAggregated agg)
                    agg.Deaggregate(child);
                else
                    existing.Remove_Self();
            return parent;
        }

        public Data? Get_Existing(Data child) => parent.ChildOrDefault(child.GetType());
    }
}
