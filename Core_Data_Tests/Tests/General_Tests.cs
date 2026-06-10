namespace Core_Data_Tests;

public class General_Tests : Test_Base<Test_Data>
{
    [Test]
    public void Test_Cache()
    {
        var func = Inner_Func;
        for (int i = 0; i < Five; i++)
        for (int z = 0; z < Five; z++)
            func.Cache(i);
    }

    [Test]
    public void Test_Automap() =>
        Subject.Add(new Automap_Test_Data(One, One).Automap(new Automap_Other_Test_Data()));

    [Test]
    public void Test_Automap_To() =>
        Subject.Add(
            new Automap_To_Test_Data
            {
                Value = One,
                Other_Value = Two,
            }.Automap_To<Automap_Test_Data>()
        );

    private int Inner_Func(int arg)
    {
        Subject.Add_Message(arg);
        return arg;
    }

    private record Automap_Test_Data(int Value = Zero, int Other_Value = Zero) : Data;

    private record Automap_Other_Test_Data(int Value = Zero, int Diffrent_Value = Zero) : Data;

    private record Automap_To_Test_Data : Data
    {
        public int Value;
        public int Other_Value { get; set; }
    }
}
