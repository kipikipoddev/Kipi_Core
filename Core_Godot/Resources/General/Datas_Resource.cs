namespace Core_Godot;

[GlobalClass]
public partial class Datas_Resource : Data_Resource
{
    [Export]
    public Data_Resource[] Resources;

    public override IEnumerable<Data> Map(params object[] args) =>
        Get_Datas(args).Select(d => d.Add_Resources(Resources, args));

    protected virtual IEnumerable<Data> Get_Datas(object[] args) => [Get_Data(args)];
}
