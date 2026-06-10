namespace Core_Data;

public interface IAsync_Listener<T>
    where T : Event
{
    Task On_Event(T e);
}
