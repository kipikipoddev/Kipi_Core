namespace Core_Godot;

public static class Sprite2D_Extensions
{
    extension(Sprite2D sprite)
    {
        public void Change_X_Cords(int x) =>
            sprite.FrameCoords = new Vector2I(x, sprite.FrameCoords.Y);

        public void Change_Y_Cords(int y) =>
            sprite.FrameCoords = new Vector2I(sprite.FrameCoords.X, y);
    }
}
