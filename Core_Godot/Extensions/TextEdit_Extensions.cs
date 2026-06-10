namespace Core_Godot;

public static class TextEdit_Extensions
{
    extension(TextEdit text)
    {
        public int Int() => int.Parse(text.Text);
    }
}
