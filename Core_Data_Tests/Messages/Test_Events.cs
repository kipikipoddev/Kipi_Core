namespace Core_Data_Tests;

public record Test_Event : Event;

public record Test_Async_Event() : Event(false);
