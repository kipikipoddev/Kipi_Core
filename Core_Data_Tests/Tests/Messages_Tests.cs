namespace Core_Data_Tests;

public class Messages_Tests
    : Test_Base<Test_Data>,
        IListener<Test_Event>,
        IAsync_Listener<Test_Async_Event>
{
    [Test]
    public void Test_Command_Send_Sync() => new Test_Command(Subject).Send_Sync();

    [Test]
    public async Task Test_Command_Send() => await new Test_Command(Subject).Send();

    [Test]
    public async Task Test_Parent_Command_Send() => await new Test_Parent_Command(Subject).Send();

    [Test]
    public void Test_Event_Send()
    {
        this.Add_Listener<Test_Event>();
        new Test_Event();
    }

    [Test]
    public async Task Test_Async_Event()
    {
        this.Add_Listener<Test_Async_Event>();
        await new Test_Async_Event().Send();
    }

    [Test]
    public void Test_Remove_Listener()
    {
        this.Add_Listener<Test_Event>();
        this.Remove_Listener();
        new Test_Event();
    }

    [Test]
    public void Test_Request() => Subject.Add(new Test_Request(Subject).Send<Data>());

    [TestCase(Zero, false)]
    [TestCase(One, true)]
    public void Test_Validation_Command(int number, bool valid)
    {
        new Test_Validation_Command(Subject, number).Is_Valid().Assert_Bool(valid);
    }

    [Test]
    public void Assert_Null_Parameter_Validation()
    {
        new Test_Parameter_Validation_Command(null, One, "Str", One).Assert_Invalid();
    }

    [Test]
    public void Assert_Zero_Parameter_Validation()
    {
        new Test_Parameter_Validation_Command(Subject, Zero, "Str", One).Assert_Invalid();
    }

    [Test]
    public void Assert_Empty_Parameter_Validation()
    {
        new Test_Parameter_Validation_Command(Subject, One, string.Empty, One).Assert_Invalid();
    }

    [Test]
    public void Assert_Range_Validation()
    {
        new Test_Parameter_Validation_Command(Subject, One, string.Empty, Five).Assert_Invalid();
    }

    [Test]
    public void Assert_Parameter_Validation_Valid()
    {
        new Test_Parameter_Validation_Command(Subject, One, "Str", One).Assert_Valid();
    }

    public void On_Event(Test_Event e) => Subject.Add_Message();

    public async Task On_Event(Test_Async_Event e) => Subject.Add_Message();
}
