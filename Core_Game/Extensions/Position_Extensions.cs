namespace Core_Game;

public static class Position_Extensions
{
    public static IEnumerable<Position> Get_Surrounding(
        this Position position,
        bool include_self = false
    )
    {
        for (int dx = -1; dx <= 1; dx++)
        for (int dy = -1; dy <= 1; dy++)
            if (dx != 0 || dy != 0 || include_self)
                yield return new Position(position.X + dx, position.Y + dy);
    }

    public static IEnumerable<Position> Get_Adjacent(this Position position) =>
        Enum.GetValues<Directions>().Select(d => position.In_Direction(d));

    public static Position In_Direction(this Position position, Directions direction) =>
        direction switch
        {
            Directions.Left => new(position.X - 1, position.Y),
            Directions.Up => new(position.X, position.Y - 1),
            Directions.Right => new(position.X + 1, position.Y),
            Directions.Down => new(position.X, position.Y + 1),
            _ => position,
        };

    public static IEnumerable<Directions> Get_Directions(this Position position, Position target)
    {
        if (position.X < target.X)
            yield return Directions.Left;
        if (position.X > target.X)
            yield return Directions.Right;
        if (position.Y > target.Y)
            yield return Directions.Down;
        if (position.Y < target.Y)
            yield return Directions.Up;
    }

    public static Directions Get_Direction(this Position position, Position target) =>
        Get_Directions(position, target).First();

    public static bool Is_Edge(this Position position, int size) =>
        position.X == 0 | position.X == size - 1 | position.Y == 0 | position.Y == size - 1;

    public static bool Is_Close(this Position position, Position target) =>
        position.Equals(target)
        || Enum.GetValues<Directions>().Any(d => position.In_Direction(d).Equals(target));

    public static int Distance(this Position position, Position target) =>
        Math.Abs(position.X - target.X) + Math.Abs(position.Y - target.Y);
}
