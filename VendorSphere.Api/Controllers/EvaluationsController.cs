using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendorSphere.Api.Dtos;
using VendorSphere.Api.Security;
using VendorSphere.Api.Services;

namespace VendorSphere.Api.Controllers;

[ApiController]
[Route("api/evaluations")]
[Authorize(Roles = Roles.AdminOrOfficer)]
public class EvaluationsController(IEvaluationService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ScoreboardRowDto>>> Scoreboard(CancellationToken ct) =>
        Ok(await service.GetScoreboardAsync(ct));

    [HttpGet("vendors/{vendorId:int}/history")]
    public async Task<ActionResult<IReadOnlyList<EvaluationHistoryDto>>> History(int vendorId, CancellationToken ct) =>
        Ok(await service.GetHistoryAsync(vendorId, ct));

    [HttpPost("vendors/{vendorId:int}"), Authorize(Roles = Roles.OrgAdmin)]
    public async Task<ActionResult<ScoreDto>> Evaluate(int vendorId, CancellationToken ct) =>
        Ok(await service.EvaluateAsync(vendorId, ct));

    [HttpPost("run-all"), Authorize(Roles = Roles.OrgAdmin)]
    public async Task<ActionResult<IReadOnlyList<ScoreDto>>> RunAll(CancellationToken ct) =>
        Ok(await service.EvaluateAllAsync(ct));
}