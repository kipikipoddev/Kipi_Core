namespace Core_Data;

public abstract record Int_Data(int Value = 0) : Value_Data<int>(Value), IAggregated
{
    protected virtual bool Remove_If_Zero => true;

    public void Aggregate(Data data)
    {
        Value += ((Int_Data)data).Value;
    }

    public void Deaggregate(Data data)
    {
        Value -= ((Int_Data)data).Value;
        if (Value <= 0 && Remove_If_Zero)
            this.Remove_Self();
    }
}
