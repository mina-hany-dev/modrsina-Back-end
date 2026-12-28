using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Implementation
{
    public class AffliateService : IAffiliateService
    {
        private readonly IAffliate _affiliateRepo;
        private readonly IUserRepo _userRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserAffiliate _useraffiliate;

        public AffliateService(
            IAffliate affiliateRepo,
            IUserRepo userRepo,
            IUnitOfWork unitOfWork,
            IUserAffiliate userAffiliate)
        {
            _affiliateRepo = affiliateRepo;
            _userRepo = userRepo;
            _unitOfWork = unitOfWork;
            _useraffiliate = userAffiliate;
        }

        public async Task CreateAsync(
            Guid userPublicId,
            int percentage)
        {
            var userId = await _userRepo.GetIdByPublicId(userPublicId);
            string code = TeacherCodeService.GenerateRandomCode(10);
            if (userId == null)
                throw new NotFoundException("User not found.");

            var affiliate = new Affiliate(
                userId.Value,
                code,
                percentage);

            await _affiliateRepo.AddAsync(affiliate);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<Affiliate> EnsureAffiliateAsync(
            Guid userPublicId,
            int percentage)
        {
            var userId = await _userRepo.GetIdByPublicId(userPublicId);

            if (userId == null)
                throw new NotFoundException("User not found.");

            var existing = await _affiliateRepo.GetByIdAsync(userId.Value);

            if (existing is not null)
                return existing;

            var affiliate = new Affiliate(
                userId.Value,
                TeacherCodeService.GenerateRandomCode(10),
                percentage);

            await _affiliateRepo.AddAsync(affiliate);

            await _unitOfWork.SaveChangesAsync();

            return affiliate;
        }

        public async Task UpdateCodeAsync(int affiliateId, string code)
        {
            var affiliate = await _affiliateRepo.GetByIdAsync(affiliateId);

            affiliate.UpdateCode(code);

            await _affiliateRepo.UpdateAsync(affiliate);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdatePercentageAsync(
            int affiliateId,
            int percentage)
        {
            var affiliate = await _affiliateRepo.GetByIdAsync(affiliateId);

            affiliate.UpdatePercentage(percentage);

            await _affiliateRepo.UpdateAsync(affiliate);

            await _unitOfWork.SaveChangesAsync();
        }
        public async Task GenerateNewUserAffiliate(string Code, int NewTeacherId)
        {
            bool isNewTeacherExist =
                await _useraffiliate.ExistsByNewTeacherIdAsync(NewTeacherId);

            if (isNewTeacherExist)
                throw new ConflictException("This teacher already has an affiliate.");

            var affiliateCode = await _affiliateRepo.GetByCodeAsync(Code);

            if (affiliateCode == null)
                throw new NotFoundException("Code is Invalid");

            var userAffiliate = UserAffiliate.Create(
                affiliateCode.UserId,
                NewTeacherId,
                affiliateCode.Id
            );

            await _useraffiliate.AddAsync(userAffiliate);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
