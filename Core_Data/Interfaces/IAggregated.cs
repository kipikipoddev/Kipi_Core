namespace Core_Data;

public interface IAggregated
{
    void Aggregate(Data data);
    void Deaggregate(Data data);
}
