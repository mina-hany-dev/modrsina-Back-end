namespace Modrsina.Models
{
    public class CoursePurchaseForm
    {
        public Guid CoursePublicId { get; set; }
        public IFormFile? PriceImg { get; set; }
    }
}
