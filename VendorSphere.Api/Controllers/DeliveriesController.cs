using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Security;
using VendorSphere.Api.Services;

namespace VendorSphere.Api.Controllers;

[ApiController]
[Route("api/orders/{orderId:int}/deliveries")]
[Authorize(Roles = Roles.Officer)]
public class DeliveriesController(IDeliveryService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Record(int orderId, RecordDeliveryRequest request, CancellationToken ct) =>
        Ok(await service.RecordAsync(orderId, request, ct));
}