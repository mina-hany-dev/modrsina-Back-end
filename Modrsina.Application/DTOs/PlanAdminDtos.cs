using Modrsina.Domain.enums;

namespace Modrsina.Application.DTOs
{
    public class PlanDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public double Space { get; set; }
        public decimal Price { get; set; }
        public int CountOfStudent { get; set; }
        public bool ViewControl { get; set; }
        public int? ViewsForEachVedio { get; set; }
        public bool DefaultPlan { get; set; }
        public bool ExamProctoring { get; set; }
        public bool ExportData { get; set; }
        public int? DurationInDays { get; set; }
    }

    public class AddPlanDto
    {
        public string Title { get; set; } = string.Empty;
        public double Space { get; set; }
        public decimal Price { get; set; }
        public int CountOfStudent { get; set; }
        public bool ViewControl { get; set; }
        public int? ViewsForEachVedio { get; set; }
        public bool DefaultPlan { get; set; }
        public bool ExamProctoring { get; set; }
        public bool ExportData { get; set; }
        public int? DurationInDays { get; set; }
    }

    public class UpdatePlanDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public double Space { get; set; }
        public decimal Price { get; set; }
        public int CountOfStudent { get; set; }
        public bool ViewControl { get; set; }
        public int? ViewsForEachVedio { get; set; }
        public bool ExamProctoring { get; set; }
        public bool ExportData { get; set; }
        public int? DurationInDays { get; set; }
    }

    public class UpdateAdditionDto
    {
        public int Id { get; set; }
        public int Count { get; set; }
        public decimal Price { get; set; }
        public AdditionType AdditionType { get; set; }
    }
}
