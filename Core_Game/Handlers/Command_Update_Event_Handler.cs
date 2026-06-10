namespace Core_Game;

public static class Command_Update_Event_Handler
{
    [Handler(Handler_Order.Last)]
    public static void Handle(Command cmd) => new Update_Event();
}
