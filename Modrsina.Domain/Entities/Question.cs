using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modrsina.Domain.Entities
{
    public class Question
    {
        [Key]
        public int Id { get; private set; }

        public string Title { get; private set; } = string.Empty;

        public string? QuestionExplain { get; private set; } = string.Empty;
        public int QuestionDegree { get; private set; }

        public QuestionType QuestionType { get; private set; }

        public int ExamId { get; private set; }

        [ForeignKey(nameof(ExamId))]
        public Exam Exam { get; private set; } = null!;

        // EF Core
        private Question()
        {
        }

        // Factory Method
        public static Question Create(
            string title,
            string questionExplain,
            QuestionType questionType,
            int examId,
            int QuestionDegree)
        {
            ValidateTitle(title);
            ValidateQuestionExplain(questionExplain);
            ValidateQuestionType(questionType);
            ValidateExamId(examId);
            ValidateDegree(QuestionDegree);

            return new Question
            {
                Title = title,
                QuestionExplain = questionExplain,
                QuestionType = questionType,
                ExamId = examId,
            };
        }

        // Update
        public void UpdateTitle(string title)
        {
            ValidateTitle(title);
            Title = title.Trim();
        }
        public static void ValidateDegree(int Degree)
        {
            if(Degree <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Degree),
                    "Exam ID must be greater than zero.");
            }
        }

        public void UpdateQuestionExplain(string questionExplain)
        {
            ValidateQuestionExplain(questionExplain);
            QuestionExplain = questionExplain.Trim();
        }

        public void UpdateQuestionType(QuestionType questionType)
        {
            ValidateQuestionType(questionType);
            QuestionType = questionType;
        }

        public void ChangeExam(int examId)
        {
            ValidateExamId(examId);
            ExamId = examId;
        }

        // Validation
        private static void ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException(
                    "Question title cannot be empty.",
                    nameof(title));
        }

        private static void ValidateQuestionExplain(string questionExplain)
        {
            if (string.IsNullOrWhiteSpace(questionExplain))
                throw new ArgumentException(
                    "Question explanation cannot be empty.",
                    nameof(questionExplain));
        }

        private static void ValidateQuestionType(QuestionType questionType)
        {
            if (!Enum.IsDefined(typeof(QuestionType), questionType))
                throw new ArgumentException(
                    "Invalid question type.",
                    nameof(questionType));
        }

        private static void ValidateExamId(int examId)
        {
            if (examId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(examId),
                    "Exam ID must be greater than zero.");
        }
    }
}