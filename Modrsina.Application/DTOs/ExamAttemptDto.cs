using Modrsina.Domain.enums;

namespace Modrsina.Application.DTOs
{
    public class ExamForStudentDto
    {
        public Guid PublicId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DurationInMinutes { get; set; }
        public string AttemptToken { get; set; } = string.Empty;
        public long ExpireAt { get; set; }
        public List<ExamQuestionDto> Questions { get; set; } = new List<ExamQuestionDto>();
    }

    public class ExamQuestionDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? QuestionExplain { get; set; }
        public int QuestionDegree { get; set; }
        public QuestionType QuestionType { get; set; }
        public List<ExamQuestionOptionDto> Options { get; set; } = new List<ExamQuestionOptionDto>();
    }

    public class ExamQuestionOptionDto
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
    }

    public class SubmitExamDto
    {
        public string AttemptToken { get; set; } = string.Empty;
        public List<SubmitAnswerDto> Answers { get; set; } = new List<SubmitAnswerDto>();
    }

    public class SubmitAnswerDto
    {
        public int QuestionId { get; set; }
        public int? SelectedOptionId { get; set; }
        public bool? TrueFalseAnswer { get; set; }
    }

    public class ExamResultDto
    {
        public int AttemptId { get; set; }
        public Guid PublicId { get; set; }
        public int Score { get; set; }
        public int TotalMarks { get; set; }
        public DateTime SubmittedAt { get; set; }
    }

    public class ExamReviewDto
    {
        public ExamResultDto Result { get; set; } = null!;
        public string ExamTitle { get; set; } = string.Empty;
        public List<ExamReviewQuestionDto> Questions { get; set; } = new List<ExamReviewQuestionDto>();
    }

    public class ExamReviewQuestionDto
    {
        public int QuestionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? QuestionExplain { get; set; }
        public int QuestionDegree { get; set; }
        public QuestionType QuestionType { get; set; }
        public string? StudentAnswer { get; set; }
        public string CorrectAnswer { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int AwardedDegree { get; set; }
    }
}
