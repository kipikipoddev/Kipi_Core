namespace Core_Godot;

public static class Vector_Extensions
{
    public static Vector2 To_Vector(this int number) => new(number, number);

    public static Vector2 To_Vector(this float number) => new(number, number);

    public static Vector2 Convert(this Position position, int multiply = 0) =>
        new Vector2(position.X * multiply, position.Y * multiply);

    public static Vector2 In_Direction(this Vector2 pos, Directions dir, int tile) =>
        dir switch
        {
            Directions.Left => new(pos.X - tile, pos.Y),
            Directions.Up => new(pos.X, pos.Y - tile),
            Directions.Right => new(pos.X + tile, pos.Y),
            Directions.Down => new(pos.X, pos.Y + tile),
            _ => pos,
        };
}
