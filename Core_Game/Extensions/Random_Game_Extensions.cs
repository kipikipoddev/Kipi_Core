namespace Core_Game;

public static class Random_Game_Extensions
{
    public static Position Random_Position(this int size) =>
        new(size.Random_Int(-size), size.Random_Int(-size));
}
