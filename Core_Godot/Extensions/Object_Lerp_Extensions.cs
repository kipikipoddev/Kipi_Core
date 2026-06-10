namespace Core_Godot;

public static class Object_Lerp_Extensions
{
    extension(float weight)
    {
        public object Multilerp(params object[] values)
        {
            var abs_weight = MathF.Abs(weight);
            int index = Get_Index(values, abs_weight);
            var value = Lerp(abs_weight - index, values[index], values[index + 1]);

            return weight < 0 ? value.Negate() : value;
        }

        public object Lerp(object obj1, object obj2) =>
            obj1 is Vector2 vector_obj ? vector_obj.Lerp((Vector2)obj2, weight)
            : obj1 is Color color_obj ? color_obj.Lerp((Color)obj2, weight)
            : obj1 is float float_obj ? Mathf.Lerp(float_obj, (float)obj2, weight)
            : obj1 is int int_obj ? Mathf.Lerp(int_obj, (int)obj2, weight)
            : (object)default;

        private static int Get_Index(object[] values, float abs_weight) =>
            Mathf.Clamp((int)MathF.Floor(abs_weight), 0, values.Length - 2);
    }
}
