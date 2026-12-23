using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Security;
using VendorSphere.Api.Services;

namespace VendorSphere.Api.Controllers;

[ApiController]
[Route("api/recommendations")]
[Authorize(Roles = Roles.AdminOrOfficer)]
public class RecommendationsController(IRecommendationService service) : ControllerBase
{
    [HttpGet("priorities")]
    public ActionResult<IReadOnlyList<PriorityDto>> Priorities() => Ok(service.GetPriorities());

    [HttpPost]
    public async Task<ActionResult<RecommendationDto>> Recommend(RecommendationRequest request, CancellationToken ct) =>
        Ok(await service.RecommendAsync(request, ct));
}