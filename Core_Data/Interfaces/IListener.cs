namespace Core_Data;

public interface IListener<T>
    where T : Event
{
    void On_Event(T e);
}
