using Modrsina.Domain.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.DTOs
{
    public class QuestionDto
    {
        public int Id { get; set; }
    }
    public class AddQuestionDto
    {
        public string Title { get; private set; } = string.Empty;
        public string? QuestionExplain { get; private set; } = string.Empty;
        public int QuestionDegree { get; private set; }
        public QuestionType QuestionType { get; private set; }
    }
    public class ReturnQuetion : QuestionDto
    {
        public string Title { get; private set; } = string.Empty;
        public string? QuestionExplain { get; private set; } = string.Empty;
        public int QuestionDegree { get; private set; }
        public QuestionType QuestionType { get; private set; }
    }
    public class QuestionRequest
    {
        public List<AddQuestionDto> addQuestionDtos { get; set; } = new List<AddQuestionDto>();
        public int examId { get; set; }
    }
}
