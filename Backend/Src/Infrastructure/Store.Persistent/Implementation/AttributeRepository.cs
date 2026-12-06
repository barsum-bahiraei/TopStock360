using Microsoft.EntityFrameworkCore;
using Store.Domain.Attribute;
using Store.Persistent.Database.StoreDbContext;

namespace Store.Persistent.Implementation;

public class AttributeRepository(StoreDbContext context) : IAttributeRepository
{
    public async Task<List<AttributeEntity>> ListAsync(CancellationToken cancellation)
    {
        var result = await context.Attributes
            .Include(x => x.Options.OrderBy(option => option.DisplayOrder))
            .ToListAsync(cancellation);
        return result;
    }

    public async Task<AttributeEntity?> GetAsync(int id, CancellationToken cancellation)
    {
        var result = await context.Attributes
            .Include(x => x.Options.OrderBy(option => option.DisplayOrder))
            .FirstOrDefaultAsync(x => x.Id == id, cancellation);
        return result;
    }

    public async Task<AttributeEntity> CreateAsync(AttributeEntity entity, CancellationToken cancellation)
    {
        await context.AddAsync(entity, cancellation);
        await context.SaveChangesAsync(cancellation);
        return entity;
    }

    public async Task<AttributeEntity?> UpdateAsync(AttributeEntity input, CancellationToken cancellation)
    {
        var entity = await context.Attributes
            .Include(x => x.Options)
            .FirstOrDefaultAsync(x => x.Id == input.Id, cancellation);
        if (entity == null)
            return null;

        var requestedValueList = input.Options.Select(x => x.Value).ToList();
        var requestedValues = requestedValueList.ToHashSet(StringComparer.Ordinal);
        var removedValues = entity.Options
            .Where(x => !requestedValues.Contains(x.Value))
            .Select(x => x.Value)
            .ToList();
        var hasInvalidProductValues = removedValues.Count > 0 && await context.ProductAttributes
            .AnyAsync(x => x.AttributeId == input.Id && removedValues.Contains(x.Value), cancellation);
        if (!hasInvalidProductValues && input.Type == AttributeTypeEnum.SingleSelect)
            hasInvalidProductValues = await context.ProductAttributes
                .AnyAsync(x => x.AttributeId == input.Id && !requestedValueList.Contains(x.Value), cancellation);
        if (hasInvalidProductValues)
            return null;

        entity.Name = input.Name;
        entity.Unit = input.Unit;
        entity.Type = input.Type;

        foreach (var option in entity.Options.Where(x => !requestedValues.Contains(x.Value)).ToList())
            entity.Options.Remove(option);

        foreach (var requestedOption in input.Options)
        {
            var option = entity.Options.FirstOrDefault(x => x.Value == requestedOption.Value);
            if (option == null)
                entity.Options.Add(new AttributeOptionEntity
                {
                    Value = requestedOption.Value,
                    DisplayOrder = requestedOption.DisplayOrder
                });
            else
                option.DisplayOrder = requestedOption.DisplayOrder;
        }

        await context.SaveChangesAsync(cancellation);
        return entity;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellation)
    {
        var entity = await context.Attributes.FirstOrDefaultAsync(x => x.Id == id, cancellation);
        context.Attributes.Remove(entity);
        await context.SaveChangesAsync(cancellation);
    }
}
