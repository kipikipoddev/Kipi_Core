using System.Threading;

namespace Core_Godot;

public record Animation_Data(string Name, float Speed, bool Is_Loop) : Data
{
    public Action<float> Delta_Func;
    public SemaphoreSlim Semaphore = new(0);
}
