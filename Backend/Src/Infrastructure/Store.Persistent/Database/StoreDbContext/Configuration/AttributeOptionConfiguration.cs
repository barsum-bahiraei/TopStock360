using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Attribute;

namespace Store.Persistent.Database.StoreDbContext.Configuration;

public class AttributeOptionConfiguration : IEntityTypeConfiguration<AttributeOptionEntity>
{
    public void Configure(EntityTypeBuilder<AttributeOptionEntity> builder)
    {
        builder.ToTable("AttributeOptions");
        builder.Property(x => x.Value).IsRequired().HasMaxLength(256);
        builder.HasOne(x => x.Attribute)
            .WithMany(x => x.Options)
            .HasForeignKey(x => x.AttributeId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.AttributeId, x.Value }).IsUnique();
        builder.HasIndex(x => new { x.AttributeId, x.DisplayOrder });
    }
}
