namespace Core_Game;

[Valid_Parent<Functions_Data>]
public record Function_Data(object Key, double A, double B) : Data, IKeyed;
