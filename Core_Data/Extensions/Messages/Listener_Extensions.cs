namespace Core_Data;

public static class Listener_Extensions
{
    private static readonly List<Listener_Data> listeners = [];

    public static void Add_Listener<T>(this IListener<T> listener)
        where T : Event => listener.Add_Listener<T>(async e => listener.On_Event(e));

    public static void Add_Listener<T>(this IAsync_Listener<T> listener)
        where T : Event => listener.Add_Listener<T>(listener.On_Event);

    public static void Remove_Listener<T>(this IListener<T> listener)
        where T : Event => listeners.RemoveAll(l => l.Listener == listener);

    public static void Clear_Listners() => listeners.Clear();

    public static Listener_Data[] Get_Listeners(Event envt) =>
        listeners.Where(l => l.Event_Type.IsAssignableFrom(envt.GetType())).ToArray();

    public record Listener_Data(Type Event_Type, Func<Event, Task> Action, object Listener);

    private static void Add_Listener<T>(this object listener, Func<T, Task> action)
        where T : Event =>
        listeners.Add(new Listener_Data(typeof(T), (e) => action((T)e), listener));
}
