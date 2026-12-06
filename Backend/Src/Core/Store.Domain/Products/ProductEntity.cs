using Store.Domain.Accounts;
using Store.Domain.Categories;
using Store.Domain.Invoices;

namespace Store.Domain.Products;

public class ProductEntity : BaseEntity
{
    public string Name { get; set; }
    public string? ShortDescription { get; set; }
    public string? LongDescription { get; set; }
    public decimal Discount { get; set; }
    public int CategoryId { get; set; }
    public int UserId { get; set; }
    public int? ProductBrandId { get; set; }
    public CategoryEntity Category { get; set; }
    public UserEntity User { get; set; }
    public ProductBrandEntity? ProductBrand { get; set; }
    public ICollection<ProductAttributeEntity> ProductAttributes { get; set; }
    public ICollection<ProductVariantEntity> ProductVariants { get; set; }
    public ICollection<InvoiceEntity> Invoices { get; set; }
    public ICollection<CartEntity> Carts { get; set; }
    public ICollection<ProductCommentEntity> ProductComments { get; set; }
    public ICollection<ProductBookmarkEntity> ProductBookmarks { get; set; }
}
