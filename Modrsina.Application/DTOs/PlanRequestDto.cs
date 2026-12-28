using Modrsina.Application.Interface;
using Modrsina.Domain.enums;

namespace Modrsina.Application.DTOs
{
    public class CreatePlanRequestDto
    {
        public int PlanId { get; set; }
        public IImageFile? PriceImg { get; set; }
    }

    public class PlanRequestDto
    {
        public int Id { get; set; }
        public int PlanId { get; set; }
        public string PlanTitle { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public State State { get; set; }
        public string PriceImg { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
