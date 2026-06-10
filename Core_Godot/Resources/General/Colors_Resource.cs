namespace Core_Godot;

[GlobalClass]
public partial class Colors_Resource : Resource
{
    [Export]
    public Godot.Color Red;

    [Export]
    public Godot.Color Yellow;

    [Export]
    public Godot.Color Green;

    [Export]
    public Godot.Color Blue;

    [Export]
    public Godot.Color White;

    [Export]
    public Godot.Color Black;

    [Export]
    public Godot.Color Gray;

    public Godot.Color Get_Color(Core_Game.Colors colors)
    {
        return colors switch
        {
            Core_Game.Colors.Red => Red,
            Core_Game.Colors.Yellow => Yellow,
            Core_Game.Colors.Green => Green,
            Core_Game.Colors.Blue => Blue,
            Core_Game.Colors.White => White,
            Core_Game.Colors.Gray => Gray,
            _ => Black,
        };
    }
}
