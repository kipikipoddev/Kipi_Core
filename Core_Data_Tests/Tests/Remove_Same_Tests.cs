namespace Core_Data_Tests;

public class Remove_Same_Tests : Test_Base<Test_Data>
{
    private Test_Data clone;

    [SetUp]
    public override void Setup()
    {
        base.Setup();
        clone = Subject.Clone();
    }

    [Test]
    public void Test_Remove_Same()
    {
        Subject.Remove_Same(clone);
    }

    [Test]
    public void Test_Remove_Same_When_Child_Changed_Value()
    {
        clone.Child<Test_Int_Data>().Value = Five;
        Subject.Remove_Same(clone);
    }

    [Test]
    public void Test_Remove_Same_When_Grandchild_Changed_Value()
    {
        clone.Child<Test_Int_Data>().Child<Test_Int_Data>().Value = Five;
        Subject.Remove_Same(clone);
    }

    [Test]
    public void Test_Remove_Same_When_Child_Changed_Field_Value()
    {
        clone.Child<Test_Int_Data>().Test_Value = Five;
        Subject.Remove_Same(clone);
    }

    protected override Test_Data Get_Subject() =>
        new Test_Data().Add(Two.For(i => new Test_Int_Data(i).Add(new Test_Int_Data(i))));
}
