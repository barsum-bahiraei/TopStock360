using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Categories;

namespace Store.Persistent.Database.StoreDbContext.Configuration;

public class CategoryAttributeConfiguration : IEntityTypeConfiguration<CategoryAttributeEntity>
{
    public void Configure(EntityTypeBuilder<CategoryAttributeEntity> builder)
    {
        builder.ToTable("CategoriesAttributes", table =>
        {
            table.HasCheckConstraint("CK_CategoriesAttributes_CardDisplayOrder",
                "\"CardDisplayOrder\" IS NULL OR \"CardDisplayOrder\" BETWEEN 1 AND 3");
            table.HasCheckConstraint("CK_CategoriesAttributes_DetailDisplayOrder",
                "\"DetailDisplayOrder\" IS NULL OR \"DetailDisplayOrder\" > 0");
        });
        builder.HasOne(x => x.Category)
            .WithMany(x => x.CategoryAttributes)
            .HasForeignKey(x => x.CategoryId);
        builder.HasOne(x => x.Attribute)
            .WithMany(x => x.CategoryAttributes)
            .HasForeignKey(x => x.AttributeId);
        builder.HasIndex(x => new { x.CategoryId, x.AttributeId }).IsUnique();
        builder.Property(x => x.CardIcon).HasMaxLength(64);
        builder.HasIndex(x => new { x.CategoryId, x.CardDisplayOrder }).IsUnique()
            .HasFilter("\"CardDisplayOrder\" IS NOT NULL");
        builder.HasIndex(x => new { x.CategoryId, x.DetailDisplayOrder }).IsUnique()
            .HasFilter("\"DetailDisplayOrder\" IS NOT NULL");
    }
}
