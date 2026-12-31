using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.DTOs
{
    public class Examdto
    {
        public int Id { get; set; }
        public Guid PublicId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int TotalMarks { get;  set; }
        public int DurationInMinutes { get;  set; }
        public bool IsActive { get;  set; }
        public DateTime CreatedAt { get;  set; }
        public DateTime? UpdatedAt { get;  set; }
    }
    public class AddExamDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get;  set; }
        public int DurationInMinutes { get; set; }
        public int CourseId { get; set; }
    }

    public class UpdateExamDto
    {
        public Guid PublicId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int DurationInMinutes { get; set; }
    }

    public class SetExamActiveDto
    {
        public Guid PublicId { get; set; }
        public bool IsActive { get; set; }
    }

    public class ExamDetailsDto
    {
        public Examdto Exam { get; set; } = null!;
        public List<ExamQuestionDto> Questions { get; set; } = new List<ExamQuestionDto>();
    }

    public class ExamResultsDto
    {
        public Guid PublicId { get; set; }
        public string Title { get; set; } = null!;
        public int TotalMarks { get; set; }
        public List<ExamAttemptResultDto> Attempts { get; set; } = new List<ExamAttemptResultDto>();
    }

    public class ExamAttemptResultDto
    {
        public Guid PublicId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentPhone { get; set; } = string.Empty;
        public int Score { get; set; }
        public int TotalMarks { get; set; }
        public DateTime SubmittedAt { get; set; }
    }
}
