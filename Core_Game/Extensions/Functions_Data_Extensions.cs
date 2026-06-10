namespace Core_Game;

public static class Functions_Data_Extensions
{
    public static double Get_Value<TKey>(this Functions_Data functions, TKey key, double value)
        where TKey : notnull
    {
        var function = functions.Child<Function_Data>(key);
        return function.A + function.B * value;
    }

    public static int Get_Int_Value<TKey>(this Functions_Data functions, TKey key, double value)
        where TKey : notnull => (int)functions.Get_Value(key, value);
}
