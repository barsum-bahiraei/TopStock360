using Store.Service.Attributes;

namespace Store.Domain.Attribute.Models.Output;

public class AttributeUpdateOutput
{
    public int Id { get; set; }
    public string Name { get; set; }
    public AttributeUnitEnum Unit { get; set; }
    public AttributeTypeEnum Type { get; set; }
    public List<string> Options { get; set; } = [];
}
