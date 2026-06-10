namespace Core_Data;

public record Event : Message
{
    public Event(bool is_send = true)
    {
        if (is_send)
            this.Send();
    }
}
