namespace Core_Data;

public static class Dictionary_Extensions
{
    extension<TKey, TValue>(Dictionary<TKey, TValue> dictionary)
        where TKey : notnull
        where TValue : notnull
    {
        public TValue? Get_Or_Default(TKey key, TValue? default_value = default) =>
            dictionary.TryGetValue(key, out TValue? value) ? value : default_value;

        public TValue Get_Or_Set(TKey key, TValue value)
        {
            if (!dictionary.ContainsKey(key))
                dictionary[key] = value;
            return dictionary[key];
        }

        public TValue Get_Or_Call_Func(TKey key, Func<TValue> value_getter)
        {
            if (!dictionary.ContainsKey(key))
                dictionary[key] = value_getter();
            return dictionary[key];
        }

        public Dictionary<TKey, TValue> Union(Dictionary<TKey, TValue> other)
        {
            foreach (var kvp in other)
                dictionary[kvp.Key] = kvp.Value;
            return dictionary;
        }
    }
}
