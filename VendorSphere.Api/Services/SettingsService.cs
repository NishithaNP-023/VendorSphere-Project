using VendorSphere.Api.Dtos;
using VendorSphere.Api.Exceptions;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;

namespace VendorSphere.Api.Services;

public interface ISettingsService
{
    Task<SettingsDto> GetAsync(CancellationToken ct);
    Task<SettingsDto> UpdateAsync(UpdateSettingsRequest request, CancellationToken ct);
}

public class SettingsService(ISettingsRepository settings) : ISettingsService
{
    private static readonly SettingsDto Defaults = new(40, 40, 20, 3);

    public async Task<SettingsDto> GetAsync(CancellationToken ct)
    {
        var s = await settings.GetAsync(ct);
        return s is null ? Defaults : ToDto(s);
    }

    public async Task<SettingsDto> UpdateAsync(UpdateSettingsRequest r, CancellationToken ct)
    {
        if (r.DeliveryWeight + r.QualityWeight + r.PricingWeight != 100)
            throw new BusinessRuleException("The three weights must add up to 100.");

        var s = await settings.GetAsync(ct);
        if (s is null)
        {
            s = new OrganizationSetting();   // OrganizationId is filled in automatically
            settings.Add(s);
        }
        s.DeliveryWeight = r.DeliveryWeight;
        s.QualityWeight = r.QualityWeight;
        s.PricingWeight = r.PricingWeight;
        s.MinCompletedOrders = r.MinCompletedOrders;

        await settings.SaveChangesAsync(ct);
        return ToDto(s);
    }

    private static SettingsDto ToDto(OrganizationSetting s) =>
        new(s.DeliveryWeight, s.QualityWeight, s.PricingWeight, s.MinCompletedOrders);
}