using Newtonsoft.Json;

namespace Core_Data;

public record Data
{
    public Guid Id { get; set; }

    [JsonIgnore]
    public Data? Parent { get; set; }

    public List<Data> Children { get; } = [];

    public bool ShouldSerializeChildren() => this.Has_Children;

    public bool ShouldSerializeId() => Id != Guid.Empty;

    public Data()
    {
        Id = Random_Extensions.Get_Guid();
    }
}
