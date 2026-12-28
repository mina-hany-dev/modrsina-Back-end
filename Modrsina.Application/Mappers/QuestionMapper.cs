using Modrsina.Application.DTOs;
using Modrsina.Domain.Entities;

namespace Modrsina.Application.Mappers
{
    public static class QuestionMapper
    {
        public static Question ToEntity(AddQuestionDto dto, int examId)
        {
            return Question.Create(
                dto.Title,
                dto.QuestionExplain,
                dto.QuestionType,
                examId,
                dto.QuestionDegree,
                dto.Options.Select(x => new QuestionOption(x.Text, x.IsCorrect)),
                dto.CorrectAnswer
            );
        }

        public static List<Question> ToEntities(
            List<AddQuestionDto> dtos,
            int examId)
        {
            return dtos
                .Select(dto => ToEntity(dto, examId))
                .ToList();
        }
    }
}