namespace Core_Data;

public static class Int_Data_Extensions
{
    extension(Int_Data data)
    {
        public bool Is_Min => data.Value == 0;
        public bool Not_Min => data.Value > 0;
    }
}
