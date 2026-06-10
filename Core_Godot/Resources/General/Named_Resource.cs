namespace Core_Godot;

[GlobalClass]
public partial class Named_Resource : Datas_Resource
{
    [Export]
    public string Name
    {
        get
        {
            if (string.IsNullOrEmpty(field))
            {
                var slash = ResourcePath.LastIndexOf('/') + 1;
                var dot = ResourcePath.LastIndexOf('.');
                field = ResourcePath[slash..dot];
            }
            return field;
        }
        set;
    }
}
