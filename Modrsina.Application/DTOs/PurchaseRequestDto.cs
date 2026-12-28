using Modrsina.Application.Interface;
using Modrsina.Domain.enums;

namespace Modrsina.Application.DTOs
{
    public class CreatePlanRequestDto
    {
        public int PlanId { get; set; }
        public IImageFile? PriceImg { get; set; }
    }

    public class CreateAdditionRequestDto
    {
        public int AdditionId { get; set; }
        public IImageFile? PriceImg { get; set; }
    }

    public class AddAdditionDto
    {
        public int Count { get; set; }
        public decimal Price { get; set; }
        public AdditionType AdditionType { get; set; }
    }

    public class PurchaseRequestDto
    {
        public int Id { get; set; }
        public RequestsTypes RequestsType { get; set; }
        public int TargetId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public State State { get; set; }
        public string PriceImg { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class AdditionDto
    {
        public int Id { get; set; }
        public int Count { get; set; }
        public decimal Price { get; set; }
        public AdditionType AdditionType { get; set; }
    }

    public class TeacherAdditionDto
    {
        public int Id { get; set; }
        public int AdditionId { get; set; }
        public int Count { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal Wallet { get; set; }
    }
}
