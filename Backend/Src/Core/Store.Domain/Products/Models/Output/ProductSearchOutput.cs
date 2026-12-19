using Store.Domain.Attribute;
using Store.Domain.Files;
using Store.Service.Attributes;

namespace Store.Domain.Products.Models.Output;

public class ProductSearchOutput
{
    public int TotalCount { get; set; }
    public List<ProductSearchItemOutput> Items { get; set; }
}

public class ProductSearchItemOutput
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? ShortDescription { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public decimal AverageRating { get; set; }
    public int CategoryId { get; set; }
    public string CategoryTitle { get; set; }
    public bool IsAvailable { get; set; }
    public ProductImageSearchOutput? Image { get; set; }
    public List<ProductCardAttributeOutput> CardAttributes { get; set; } = [];
}

public class ProductCardAttributeOutput
{
    public int AttributeId { get; set; }
    public string AttributeTitle { get; set; } = "";
    public string Value { get; set; } = "";
    public AttributeUnitEnum AttributeUnit { get; set; }
    public AttributeTypeEnum AttributeType { get; set; }
    public int CardDisplayOrder { get; set; }
    public string CardIcon { get; set; } = "";
}

public class ProductImageSearchOutput
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Url { get; set; }
    public bool IsMain { get; set; }
    public int? DisplayOrder { get; set; }
    public FileTypeEnum FileType { get; set; }
}
