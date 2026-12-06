using Store.Domain.Attribute;
using Store.Domain.Attribute.Models.Input;
using Store.Domain.Attribute.Models.Output;

namespace Store.Service.EntityService;

public class AttributeService(IAttributeRepository attributeRepository)
{
    public async Task<Result<List<AttributeListOutput>>> ListAsync(CancellationToken cancellation)
    {
        var entities = await attributeRepository.ListAsync(cancellation);

        var result = entities.Select(x => new AttributeListOutput
        {
            Id = x.Id,
            Name = x.Name,
            Type = x.Type,
            Unit = x.Unit,
            Options = GetOptions(x),
        }).ToList();
        return Result<List<AttributeListOutput>>.Success(result);
    }


    public async Task<Result<AttributeGetOutput?>> GetAsync(int id, CancellationToken cancellation)
    {
        var entity = await attributeRepository.GetAsync(id, cancellation);
        if (entity == null)
        {
            return Result<AttributeGetOutput?>.Failure("ویژگی یافت نشد");
        }

        var result = new AttributeGetOutput
        {
            Id = entity.Id,
            Name = entity.Name,
            Type = entity.Type,
            Unit = entity.Unit,
            Options = GetOptions(entity),
        };
        return Result<AttributeGetOutput?>.Success(result);
    }


    public async Task<Result<AttributeCreateOutput>> CreateAsync(AttributeCreateInput input,
        CancellationToken cancellation)
    {
        var validationError = Validate(input.Type, input.Unit, input.Options, out var options);
        if (validationError != null)
            return Result<AttributeCreateOutput>.Failure(validationError);

        var entity = new AttributeEntity
        {
            Name = input.Name,
            Type = input.Type,
            Unit = input.Unit,
            Options = options.Select((value, index) => new AttributeOptionEntity
            {
                Value = value,
                DisplayOrder = index
            }).ToList()
        };
        var created = await attributeRepository.CreateAsync(entity, cancellation);

        var result = new AttributeCreateOutput
        {
            Id = created.Id,
            Name = created.Name,
            Type = created.Type,
            Unit = created.Unit,
            Options = GetOptions(created),
        };
        return Result<AttributeCreateOutput>.Success(result);
    }


    public async Task<Result<AttributeUpdateOutput>> UpdateAsync(int id, AttributeUpdateInput input,
        CancellationToken cancellation)
    {
        var validationError = Validate(input.Type, input.Unit, input.Options, out var options);
        if (validationError != null)
            return Result<AttributeUpdateOutput>.Failure(validationError);
        if (await attributeRepository.GetAsync(id, cancellation) == null)
            return Result<AttributeUpdateOutput>.Failure("ویژگی یافت نشد");

        var entity = new AttributeEntity
        {
            Id = id,
            Name = input.Name,
            Type = input.Type,
            Unit = input.Unit,
            Options = options.Select((value, index) => new AttributeOptionEntity
            {
                Value = value,
                DisplayOrder = index
            }).ToList()
        };
        var updated = await attributeRepository.UpdateAsync(entity, cancellation);
        if (updated == null)
            return Result<AttributeUpdateOutput>.Failure("گزینه‌ای که در محصولات استفاده شده است قابل حذف یا تغییر نیست");

        var result = new AttributeUpdateOutput
        {
            Id = updated.Id,
            Name = updated.Name,
            Type = updated.Type,
            Unit = updated.Unit,
            Options = GetOptions(updated),
        };
        return Result<AttributeUpdateOutput>.Success(result);
    }


    public async Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellation)
    {
        await attributeRepository.DeleteAsync(id, cancellation);
        return Result<bool>.Success(true);
    }

    private static List<string> GetOptions(AttributeEntity entity) => entity.Options
        .OrderBy(x => x.DisplayOrder)
        .ThenBy(x => x.Id)
        .Select(x => x.Value)
        .ToList();

    private static string? Validate(AttributeTypeEnum type, Store.Service.Attributes.AttributeUnitEnum unit,
        List<string>? inputOptions, out List<string> options)
    {
        options = inputOptions?.Select(x => x?.Trim() ?? string.Empty).ToList() ?? [];

        if (!Enum.IsDefined(type) || !Enum.IsDefined(unit))
            return "نوع یا واحد ویژگی نامعتبر است";
        if (options.Any(string.IsNullOrWhiteSpace))
            return "گزینه ویژگی نمی‌تواند خالی باشد";
        if (options.Any(x => x.Length > 256))
            return "طول گزینه ویژگی نمی‌تواند بیشتر از ۲۵۶ نویسه باشد";
        if (options.Count != options.Distinct(StringComparer.Ordinal).Count())
            return "گزینه‌های ویژگی نمی‌توانند تکراری باشند";
        if (type == AttributeTypeEnum.SingleSelect && options.Count == 0)
            return "ویژگی انتخابی باید حداقل یک گزینه داشته باشد";
        if (type != AttributeTypeEnum.SingleSelect && options.Count > 0)
            return "فقط ویژگی انتخابی می‌تواند گزینه داشته باشد";

        return null;
    }
}
