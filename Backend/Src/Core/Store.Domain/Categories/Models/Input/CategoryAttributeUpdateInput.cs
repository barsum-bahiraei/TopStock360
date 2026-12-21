namespace Store.Domain.Categories.Models.Input;

public class CategoryAttributeUpdateInput
{
    public int CategoryId { get; set; }
    public int? CardDisplayOrder { get; set; }
    public string? CardIcon { get; set; }
    public int? DetailDisplayOrder { get; set; }
    public bool UpdateDetailDisplayOrder { get; set; }
}
