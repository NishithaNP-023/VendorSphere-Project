using VendorSphere.Api.Dtos;

namespace VendorSphere.Api.Services;

public interface IEvaluationService
{
    Task<IReadOnlyList<ScoreboardRowDto>> GetScoreboardAsync(CancellationToken ct);
    Task<IReadOnlyList<EvaluationHistoryDto>> GetHistoryAsync(int vendorId, CancellationToken ct);
    Task<ScoreDto> EvaluateAsync(int vendorId, CancellationToken ct);
    Task<IReadOnlyList<ScoreDto>> EvaluateAllAsync(CancellationToken ct);
}