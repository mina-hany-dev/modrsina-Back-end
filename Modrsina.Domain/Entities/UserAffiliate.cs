using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modrsina.Domain.Entities
{
    public class UserAffiliate
    {
        [Key]
        public int Id { get; private set; }

        // User who referred the teacher
        public int OldUserId { get; private set; }

        // Newly registered teacher
        public int NewTeacherId { get; private set; }

        // Affiliate code owner
        public int AffiliateId { get; private set; }
        public decimal incomeFromThisAffiliate { get; private set; }

        public bool Buy { get; private set; }

        public DateTime? BuyIn { get; private set; }

        [ForeignKey(nameof(AffiliateId))]
        public Affiliate Affiliate { get; private set; } = null!;

        [ForeignKey(nameof(OldUserId))]
        public UserBase UserBase { get; private set; } = null!;

        [ForeignKey(nameof(NewTeacherId))]
        public Teacher Teacher { get; private set; } = null!;

        private UserAffiliate() { }

        private UserAffiliate(
            int oldUserId,
            int newTeacherId,
            int affiliateId)
        {
            OldUserId = oldUserId;
            NewTeacherId = newTeacherId;
            AffiliateId = affiliateId;

            Buy = false;
            incomeFromThisAffiliate = 0;
        }

        public static UserAffiliate Create(
            int oldUserId,
            int newTeacherId,
            int affiliateId)
        {
            if (oldUserId <= 0 || newTeacherId <= 0 || affiliateId <= 0)
                throw new ArgumentException("Invalid ID.");

            if (oldUserId == newTeacherId)
                throw new ArgumentException("A user cannot refer himself.");

            return new UserAffiliate(
                oldUserId,
                newTeacherId,
                affiliateId);
        }

        public void MarkAsPurchased(decimal amount)
        {
            if (Buy)
                return;

            Buy = true;
            BuyIn = DateTime.UtcNow;
            updateIncome(amount);
        }
        private void updateIncome(decimal amount)
        {
            incomeFromThisAffiliate = amount;
        }
    }
}