namespace Core_Data;

public static class Event_Extensions
{
    private static int active_sends = 0;

    public static async Task Send(this Event envt)
    {
        Interlocked.Increment(ref active_sends);

        try
        {
            var name = envt.GetType().Name;
            name.Log_Start();
            foreach (var listener in Listener_Extensions.Get_Listeners(envt))
                await listener.Action(envt);
            name.Log_End();
        }
        finally
        {
            Interlocked.Decrement(ref active_sends);
        }
    }

    public static async Task Wait_For_All_Sends()
    {
        while (Interlocked.CompareExchange(ref active_sends, 0, 0) > 0)
            await Task.Delay(50);
    }
}
