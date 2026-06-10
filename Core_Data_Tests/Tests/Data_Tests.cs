namespace Core_Data_Tests;

public class Data_Tests : Test_Base<Test_Data>
{
    [TestCase(One)]
    [TestCase(Two)]
    public void Test_Aggregate(int times) =>
        times.Times(() => Subject.Aggregate(new Test_Int_Data()));

    [TestCase(One)]
    [TestCase(Two)]
    public void Test_Deaggregate(int times)
    {
        Subject.Add(new Test_Int_Data(Two));
        times.Times(() => Subject.Deaggregate(new Test_Int_Data()));
    }

    [TestCase(One)]
    [TestCase(Two)]
    public void Test_Inner_Aggregate(int times) =>
        times.Times(() => Subject.Aggregate(new Test_Int_Data().Add(new Test_Int_Data())));

    [Test]
    public void Test_Persistance()
    {
        var persistance = new Test_Persistance_Data().Add(new Test_Int_Data());
        persistance.Save();
        persistance.Children.Clear();
        persistance = persistance.Load_If_Exist();
        Subject.Add(persistance);
    }
}
