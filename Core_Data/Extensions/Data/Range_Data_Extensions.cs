namespace Core_Data;

public static class Range_Data_Extensions
{
    extension(Range_Data data)
    {
        public bool Is_Min => data.Value == 0;
        public bool Is_Max => data.Value == data.Max;
        public bool Not_Min => data.Value > 0;
    }
}
