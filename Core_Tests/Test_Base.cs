namespace Core_Tests;

public abstract class Test_Base<T>
    where T : Data
{
    private static string Test_Name => TestContext.CurrentContext.Test.MethodName!;

    protected const int Zero = 0;
    protected const int One = 1;
    protected const int Two = 2;
    protected const int Three = 3;
    protected const int Five = 5;
    protected const int Ten = 10;
    protected const string Name = nameof(Name);

    protected T Subject;
    private List<object> subjects;

    [SetUp]
    public virtual void Setup()
    {
        GetType().Assembly.Add();
        typeof(T).Assembly.Add();
        Random_Extensions.Random = new Random(0);
        Subject = Get_Subject();
        subjects = [];
    }

    [TearDown]
    public virtual void Tear_Down()
    {
        try
        {
            Listener_Extensions.Clear_Listners();
            if (!Is_Assert)
                Verifier.Verify(subjects.Union(Subject).Serialize());
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    protected virtual T Get_Subject() => Activator.CreateInstance<T>();

    protected void Add_Subject(object data) => subjects.Add(data);

    private static bool Is_Assert => Test_Name.StartsWith(nameof(Assert));
}
