namespace Core_Game;

public static class Directions_Extensions
{
    extension(Directions direction)
    {
        public int To_Degrees() =>
            direction switch
            {
                Directions.Down => 180,
                Directions.Right => 90,
                Directions.Left => 270,
                _ => 0,
            };

        public bool Is_Same_As(Directions other) =>
            direction is Directions.Left or Directions.Right
                ? other is Directions.Left or Directions.Right
                : other is Directions.Up or Directions.Down;
    }
}
