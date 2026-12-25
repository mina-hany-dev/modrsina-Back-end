using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Interface
{
    public interface IAffiliateService
    {
        Task CreateAsync(Guid userPublicId, int percentage);

        Task UpdateCodeAsync(int affiliateId, string code);

        Task UpdatePercentageAsync(int affiliateId, int percentage);
        Task GenerateNewUserAffiliate(string Code, int NewTeacherId);
    }
}
