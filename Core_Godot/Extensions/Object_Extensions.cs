namespace Core_Godot;

public static class Object_Extensions
{
    extension(object obj)
    {
        public object Add_Value(object value) =>
            obj is Vector2 vector_obj ? vector_obj + (Vector2)value
            : obj is Color color_obj ? color_obj + (Color)value
            : obj is float float_obj ? float_obj + (float)value
            : obj is int int_obj ? int_obj + (int)value
            : (object)default;

        public object Negate() =>
            obj is Vector2 vector_obj ? -vector_obj
            : obj is float float_obj ? -float_obj
            : obj is int int_obj ? -int_obj
            : (object)default;
    }
}
