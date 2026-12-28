
using Modrsina.Domain.enums;
using System.ComponentModel.DataAnnotations;

namespace Modrsina.Domain.Entities
{
    public class Requests
    {
        [Key]
        public int Id { get; private set; }

        public int UserId { get; private set; }
        // MustBeTeacher
        // The teacher who created this request

        public int ThingBuyId { get; private set; }
        // The ID of the requested item
        // PlanId / TeacherPlanId / AdditionId
        // Depends on RequestsType

        public RequestsTypes RequestsType { get; private set; }
        // Type of request
        // NewSubscription / Renewal / Addition

        public DateTime CreatedAt { get; private set; }
        // Request creation date

        public State State { get; private set; }
        // pending / approved / rejected

        public string PriceImg { get; private set; } = string.Empty;
        // Payment receipt image

        public Plans? Plan { get; private set; }
        // Selected plan if request is for a new subscription

        public TeacherPlan? TeacherPlan { get; private set; }
        // Current subscription if request is for renewal

        public Additions? Additions { get; private set; }
        // Selected addition if request is for an addition

        private Requests() { }

        public Requests(
            int userId,
            string priceimg,
            int thingBuyId,
            RequestsTypes requestsType)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid UserId");

            if (thingBuyId <= 0)
                throw new ArgumentException("Invalid ThingBuyId");

            UserId = userId;
            ThingBuyId = thingBuyId;
            RequestsType = requestsType;
            CreatedAt = DateTime.UtcNow;
            State = State.pending;
            PriceImg = priceimg;
        }

        public void Approve()
        {
            if (State != State.pending)
                throw new InvalidOperationException(
                    "Only a pending request can be approved.");

            State = State.Approved;
        }

        public void Reject()
        {
            if (State != State.pending)
                throw new InvalidOperationException(
                    "Only a pending request can be rejected.");

            State = State.NotApprove;
        }
    }
}
