namespace Core_Godot;

[GlobalClass]
public partial class Data_Resource : Resource
{
    public virtual IEnumerable<Data> Map(params object[] args) => [Get_Data(args)];

    protected virtual Data Get_Data(object[] args) => (Data)this.Automap_To(Get_Mapped_Type());

    protected virtual Type Get_Mapped_Type() =>
        GetType().Name.Replace(nameof(Resource), nameof(Data)).Get_Type();
}
