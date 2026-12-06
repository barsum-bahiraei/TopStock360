using Store.Domain.Files;
using Store.Domain.Invoices;
using Store.Domain.Products;
using Store.Domain.Sellers;
using Store.Domain.Sellers.Models.Input;
using Store.Domain.Sellers.Models.Output;

namespace Store.Service.EntityService;

public class SellerService(
    IInvoiceRepository invoiceRepository,
    IProductRepository productRepository,
    FileService fileService)
{
    private readonly SellerReportingService sellerReportingService = new(
        invoiceRepository,
        productRepository);

    public async Task<Result<SellerDashboardOutput>> DashboardAsync(int userId, SellerDashboardInput input,
        CancellationToken cancellation) => await sellerReportingService.DashboardAsync(userId, input, cancellation);

    public async Task<Result<List<SellerSalesChartOutput>>> SalesChartAsync(int userId,
        SellerSalesChartInput input, CancellationToken cancellation) =>
        await sellerReportingService.SalesChartAsync(userId, input, cancellation);

    public async Task<Result<SellerTopProductsOutput>> TopProductsAsync(int userId,
        SellerTopProductsInput input, CancellationToken cancellation) =>
        await sellerReportingService.TopProductsAsync(userId, input, cancellation);

    public async Task<Result<SellerTopVariantsOutput>> TopVariantsAsync(int userId,
        SellerTopVariantsInput input, CancellationToken cancellation) =>
        await sellerReportingService.TopVariantsAsync(userId, input, cancellation);

    public async Task<Result<List<SellerOrderStatusListOutput>>> OrderStatusesAsync(int userId,
        SellerOrderStatusesInput input, CancellationToken cancellation) =>
        await sellerReportingService.OrderStatusesAsync(userId, input, cancellation);

    public async Task<Result<SellerLowStockOutput>> LowStockAsync(int userId, SellerLowStockInput input,
        CancellationToken cancellation) => await sellerReportingService.LowStockAsync(userId, input, cancellation);

    public async Task<Result<SellerProductsWithoutSalesOutput>> ProductsWithoutSalesAsync(int userId,
        SellerProductsWithoutSalesInput input, CancellationToken cancellation) =>
        await sellerReportingService.ProductsWithoutSalesAsync(userId, input, cancellation);

    public async Task<Result<List<SellerCategorySalesOutput>>> CategorySalesAsync(int userId,
        SellerCategorySalesInput input, CancellationToken cancellation) =>
        await sellerReportingService.CategorySalesAsync(userId, input, cancellation);

    public async Task<Result<List<SellerDiscountStatisticsOutput>>> DiscountStatisticsAsync(int userId,
        SellerDiscountStatisticsInput input, CancellationToken cancellation) =>
        await sellerReportingService.DiscountStatisticsAsync(userId, input, cancellation);

    public async Task<Result<List<SellerOrderAttentionListOutput>>> OrdersAttentionAsync(int userId,
        SellerOrdersAttentionInput input, CancellationToken cancellation)
    {
        var dateError = ValidateDateRange(input.From, input.To);
        if (dateError != null)
            return Result<List<SellerOrderAttentionListOutput>>.Failure(dateError);

        if (input.InvoiceId is <= 0)
            return Result<List<SellerOrderAttentionListOutput>>.Failure("شماره سفارش نامعتبر است");

        if (input.PaymentStatus.HasValue && !IsFulfillmentStatus(input.PaymentStatus.Value))
            return Result<List<SellerOrderAttentionListOutput>>.Failure("وضعیت سفارش برای فروشنده نامعتبر است");

        PaymentStatusEnum[] paymentStatuses = input.PaymentStatus.HasValue
            ? [input.PaymentStatus.Value]
            :
            [
                PaymentStatusEnum.PaymentCompleted,
                PaymentStatusEnum.Preparing,
                PaymentStatusEnum.ReadyForShipment,
                PaymentStatusEnum.Shipping
            ];

        var result = await invoiceRepository.SellerOrdersAttentionListAsync(userId, input.InvoiceId, input.From, input.To,
            paymentStatuses, cancellation);

        return Result<List<SellerOrderAttentionListOutput>>.Success(result);
    }

    public async Task<Result<SellerOrderDetailOutput>> OrderGetAsync(int id, int userId,
        CancellationToken cancellation)
    {
        var invoice = await invoiceRepository.SellerGetAsync(id, userId, cancellation);
        if (invoice == null || !IsFulfillmentStatus(invoice.PaymentStatus))
            return Result<SellerOrderDetailOutput>.Failure("سفارش یافت نشد");

        var sellerItems = GetSellerItems(invoice, userId);
        var items = new List<SellerOrderItemOutput>();
        foreach (var item in sellerItems)
        {
            var image = await fileService.GetAsync(TableNameEnum.Products, TargetNameEnum.ProductId,
                item.ProductId, cancellation);
            items.Add(new SellerOrderItemOutput
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                CategoryName = item.Product.Category.Name,
                ProductVariantId = item.ProductVariantId,
                ProductCount = item.ProductCount,
                ProductPrice = item.ProductPrice,
                TotalPrice = item.ProductPrice * item.ProductCount,
                ImageUrl = image.Data?.Url,
                Values = item.ProductVariant.AttributeValues.Select(value =>
                    new SellerOrderVariantValueOutput
                    {
                        Id = value.Id,
                        Size = value.Size,
                        Model = value.Model,
                        ColorName = value.ColorName,
                        ColorCode = value.ColorCode
                    }).ToList()
            });
        }

        var payment = invoice.Payments.OrderBy(x => x.Id).FirstOrDefault();

        return Result<SellerOrderDetailOutput>.Success(new SellerOrderDetailOutput
        {
            Id = invoice.Id,
            TotalPrice = GetItemsAmount(sellerItems) - GetSellerDiscountShare(invoice, userId),
            TotalCount = sellerItems.Sum(item => item.ProductCount),
            CreatedAt = invoice.CreatedAt,
            UpdatedAt = invoice.UpdatedAt,
            PaymentStatus = invoice.PaymentStatus,
            PaymentMethod = invoice.PaymentMethod,
            DeliveryMethod = invoice.DeliveryMethod,
            RefId = payment?.RefId,
            SaleReferenceId = payment?.SaleReferenceId,
            Customer = new SellerOrderCustomerOutput
            {
                FirstName = invoice.User.FirstName,
                LastName = invoice.User.LastName,
                PhoneNumber = invoice.User.PhoneNumber,
                Address = invoice.User.Address,
                PostalCode = invoice.User.PostalCode,
                ProvinceName = invoice.User.Province?.Name,
                CityName = invoice.User.City?.Name,
                Latitude = invoice.User.Latitude,
                Longitude = invoice.User.Longitude
            },
            Items = items
        });
    }

    public async Task<Result<SellerOrderStatusUpdateOutput>> OrderStatusUpdateAsync(int id, int userId,
        SellerOrderStatusUpdateInput input, CancellationToken cancellation)
    {
        if (!Enum.IsDefined(input.PaymentStatus))
            return Result<SellerOrderStatusUpdateOutput>.Failure("وضعیت پرداخت نامعتبر است");

        var entity = await invoiceRepository.SellerGetAsync(id, userId, cancellation);
        if (entity == null)
            return Result<SellerOrderStatusUpdateOutput>.Failure("سفارش یافت نشد");

        if (!IsAllowedOrderStatusTransition(entity.PaymentStatus, input.PaymentStatus))
            return Result<SellerOrderStatusUpdateOutput>.Failure("تغییر وضعیت پرداخت نامعتبر است");

        entity.PaymentStatus = input.PaymentStatus;
        var updated = await invoiceRepository.UpdateAsync(entity, cancellation);

        return Result<SellerOrderStatusUpdateOutput>.Success(new SellerOrderStatusUpdateOutput
        {
            Id = updated.Id,
            PaymentStatus = updated.PaymentStatus
        });
    }

    private static string? ValidateDateRange(DateTime? from, DateTime? to)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
            return "تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد";
        return null;
    }

    private static bool IsAllowedOrderStatusTransition(PaymentStatusEnum current, PaymentStatusEnum next) =>
        IsFulfillmentStatus(current) && IsSellerSettableStatus(next);

    private static bool IsSellerSettableStatus(PaymentStatusEnum status) =>
        status is PaymentStatusEnum.Preparing
            or PaymentStatusEnum.ReadyForShipment
            or PaymentStatusEnum.Shipping
            or PaymentStatusEnum.Delivered;

    private static bool IsFulfillmentStatus(PaymentStatusEnum status) =>
        status is PaymentStatusEnum.PaymentCompleted
            or PaymentStatusEnum.Preparing
            or PaymentStatusEnum.ReadyForShipment
            or PaymentStatusEnum.Shipping
            or PaymentStatusEnum.Delivered;

    private static bool IsActiveFulfillmentStatus(PaymentStatusEnum status) =>
        status is PaymentStatusEnum.PaymentCompleted
            or PaymentStatusEnum.Preparing
            or PaymentStatusEnum.ReadyForShipment
            or PaymentStatusEnum.Shipping;

    private static List<InvoiceItemEntity> GetSellerItems(InvoiceEntity invoice, int userId) =>
        invoice.InvoiceItems.Where(x => x.Product.UserId == userId).ToList();

    private static decimal GetItemsAmount(IEnumerable<InvoiceItemEntity> items) =>
        items.Sum(x => x.ProductPrice * x.ProductCount);

    private static decimal GetSellerDiscountShare(InvoiceEntity invoice, int userId)
    {
        var subtotal = GetItemsAmount(invoice.InvoiceItems);
        if (subtotal <= 0)
            return 0;

        var payment = invoice.Payments.OrderBy(x => x.Id).FirstOrDefault();
        if (payment == null || payment.Amount >= subtotal)
            return 0;

        var sellerAmount = GetItemsAmount(GetSellerItems(invoice, userId));
        var invoiceDiscount = subtotal - payment.Amount;
        return decimal.Round(sellerAmount / subtotal * invoiceDiscount, 2, MidpointRounding.AwayFromZero);
    }

}
