namespace Core_Data_Tests;

public class Data_Validation_Tests : Test_Base<Test_Data>
{
    [Test]
    public void Assert_Invalid_Parent_Exception() =>
        Assert.Throws<Invalid_Parent_Exception>(() => new Message_Data(string.Empty).Add(Subject));

    [Test]
    public void Assert_Invalid_Child_Exception() =>
        Assert.Throws<Invalid_Child_Exception>(() =>
            new Test_Data().Add<Only_Child_Test_Data>().Add<Only_Child_Test_Data>()
        );

    [Test]
    public void Assert_No_Invalid_Child_Exception() => new Test_Data().Add<Only_Child_Test_Data>();

    [Test]
    public void Assert_Needed_Child_Exception() =>
        Assert.Throws<Missing_Child_Exception>(() => new Test_Data().Add<Needed_Child_Test_Data>());

    [Test]
    public void Assert_No_Needed_Child_Exception() =>
        new Test_Data().Add(new Needed_Child_Test_Data().Add<Test_Data>());

    [Test]
    public void Assert_Missing_Dependency_Exception() =>
        Assert.Throws<Missing_Dependency_Exception>(() =>
            new Test_Data().Add<Dependent_Test_Data>()
        );

    [Test]
    public void Assert_No_Missing_Dependency_Exception() =>
        new Test_Data().Add<Test_Data>().Add<Dependent_Test_Data>();
}
