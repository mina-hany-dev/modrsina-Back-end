using Modrsina.Domain.enums;

namespace Modrsina.Application.DTOs
{
    public class AcademicYearDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public Level Level { get; set; }
    }

    public class CreateAcademicYearDto
    {
        public string Title { get; set; } = null!;
        public Level Level { get; set; }
    }

    public class UpdateAcademicYearDto
    {
        public string Title { get; set; } = null!;
        public Level Level { get; set; }
    }
}
