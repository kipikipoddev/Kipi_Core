namespace Core_Godot;

public record Load_Resource_Request(Type Resource) : Request;

public record Load_Resource_Request<TResouce>() : Load_Resource_Request(typeof(TResouce))
    where TResouce : Datas_Resource;
