namespace Core_Data;

public abstract record Persistance_Data : Data
{
    public abstract string Folder { get; }
}
