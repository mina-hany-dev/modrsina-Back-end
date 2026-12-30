using Modrsina.Domain.enums;

namespace Modrsina.Application.DTOs
{
    public class AcYearDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public Level Level { get; set; }
    }
}