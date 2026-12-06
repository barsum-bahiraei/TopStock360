namespace Store.Domain.Attribute;

public class AttributeOptionEntity : BaseEntity
{
    public int AttributeId { get; set; }
    public AttributeEntity Attribute { get; set; }
    public string Value { get; set; }
    public int DisplayOrder { get; set; }
}
