using VendorSphere.Api.Domain;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Infrastructure;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;
using VendorSphere.Api.Security;

namespace VendorSphere.Api.Services;

public class OrderService(
    IOrderRepository orders,
    IVendorRepository vendors,
    IProductRepository products,
    IClock clock,
    ICurrentUser currentUser) : IOrderService
{
    public async Task<PagedResult<OrderListItemDto>> SearchAsync(OrderQuery query, CancellationToken ct)
    {
        var today = clock.Today;
        var (items, total) = await orders.SearchAsync(query, today, ct);
        return new PagedResult<OrderListItemDto>(
            items.Select(o => o.ToListItem(today)).ToList(), total, query.Page, query.PageSize);
    }

    public async Task<OrderDto> GetAsync(int id, CancellationToken ct) =>
        (await GetByIdOrThrowAsync(id, ct)).ToDto(clock.Today);

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken ct)
    {
        var today = clock.Today;

        if (request.ExpectedDate < today)
            throw new BusinessRuleException("Expected delivery date cannot be earlier than the order date.");

        var productIds = request.Lines.Select(l => l.ProductId).ToList();
        if (productIds.Distinct().Count() != productIds.Count)
            throw new BusinessRuleException("Each product can appear only once in an order.");

        var vendor = await vendors.GetByIdAsync(request.VendorId, ct)
                     ?? throw new NotFoundException("Vendor not found.");
        if (!vendor.IsActive)
            throw new BusinessRuleException("Inactive vendors cannot receive new orders.");

        var offers = await products.GetActiveOffersAsync(vendor.Id, productIds, ct);
        if (offers.Count != productIds.Count)
            throw new BusinessRuleException("Every item must be an active product supplied by the selected vendor.");
        var productsById = offers.ToDictionary(o => o.ProductId, o => o.Product);

        var order = new PurchaseOrder
        {
            Ponumber = await NextNumberAsync(today.Year, ct),
            VendorId = vendor.Id,
            Vendor = vendor,
            OrderDate = today,
            ExpectedDate = request.ExpectedDate,
            Status = OrderStatus.Pending,
            CreatedByUserId = currentUser.UserId!.Value
        };
        foreach (var line in request.Lines)
        {
            order.Polines.Add(new Poline
            {
                ProductId = line.ProductId,
                Product = productsById[line.ProductId],
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice
            });
        }

        orders.Add(order);
        await orders.SaveChangesAsync(ct);
        return order.ToDto(today);
    }

    public async Task<OrderDto> CancelAsync(int id, CancellationToken ct)
    {
        var order = await GetByIdOrThrowAsync(id, ct);

        if (order.Status == OrderStatus.Cancelled)
            throw new BusinessRuleException("This order is already cancelled.");
        if (order.Polines.Any(l => l.Deliveries.Count > 0))
            throw new BusinessRuleException("Orders that already have deliveries cannot be cancelled.");

        order.Status = OrderStatus.Cancelled;
        await orders.SaveChangesAsync(ct);
        return order.ToDto(clock.Today);
    }

    private async Task<string> NextNumberAsync(int year, CancellationToken ct)
    {
        var prefix = $"PO-{year}-";
        var count = await orders.CountWithPrefixAsync(prefix, ct);
        return $"{prefix}{count + 1:D4}";
    }

    private async Task<PurchaseOrder> GetByIdOrThrowAsync(int id, CancellationToken ct) =>
        await orders.GetByIdDetailedAsync(id, ct) ?? throw new NotFoundException("Order not found.");
}