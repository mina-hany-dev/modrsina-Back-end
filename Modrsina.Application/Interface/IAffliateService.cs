using Modrsina.Domain.Entities;

namespace Modrsina.Application.Interface
{
    public interface IAffiliateService
    {
        Task CreateAsync(Guid userPublicId, int percentage);

        Task UpdateCodeAsync(int affiliateId, string code);

        Task UpdatePercentageAsync(int affiliateId, int percentage);
        Task GenerateNewUserAffiliate(string Code, int NewTeacherId);
        Task<Affiliate> EnsureAffiliateAsync(Guid userPublicId, int percentage);
    }
}
