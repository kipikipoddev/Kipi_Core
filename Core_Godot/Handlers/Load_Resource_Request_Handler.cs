namespace Core_Godot;

public static class Load_Resource_Request_Handler
{
    private static readonly string Path = ".\\Resource_Files\\";

    [Handler]
    public static Data[] Handle(Load_Resource_Request req) =>
        (Path + req.Resource.Name)
            .Load_Resources()
            .SelectMany(r => ((Datas_Resource)r).Map())
            .ToArray();
}
