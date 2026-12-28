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

        public bool? CorrectAnswer { get; private set; }

        public ICollection<QuestionOption> Options { get; private set; }
            = new List<QuestionOption>();

        [ForeignKey(nameof(ExamId))]
        public Exam Exam { get; private set; } = null!;

        // EF Core
        private Question()
        {
        }

        // Factory Method
        public static Question Create(
            string title,
            string? questionExplain,
            QuestionType questionType,
            int examId,
            int QuestionDegree,
            IEnumerable<QuestionOption>? options = null,
            bool? correctAnswer = null)
        {
            ValidateTitle(title);
            ValidateQuestionExplain(questionExplain);
            ValidateQuestionType(questionType);
            ValidateExamId(examId);
            ValidateDegree(QuestionDegree);

            var question = new Question
            {
                Title = title.Trim(),
                QuestionExplain = questionExplain?.Trim(),
                QuestionType = questionType,
                ExamId = examId,
                QuestionDegree = QuestionDegree,
                CorrectAnswer = correctAnswer
            };

            if (options is not null)
            {
                foreach (var option in options)
                {
                    question.Options.Add(option);
                }
            }

            question.ValidateAnswer();

            return question;
        }

        public QuestionOption AddOption(string text, bool isCorrect = false)
        {
            if (QuestionType != QuestionType.MCQ)
                throw new InvalidOperationException(
                    "Only an MCQ question can have options.");

            var option = new QuestionOption(text, isCorrect);

            Options.Add(option);

            return option;
        }

        public void SetCorrectAnswer(bool correctAnswer)
        {
            if (QuestionType != QuestionType.TF)
                throw new InvalidOperationException(
                    "Only a true/false question has a correct answer.");

            CorrectAnswer = correctAnswer;
        }

        public void ValidateAnswer()
        {
            if (QuestionType == QuestionType.MCQ)
            {
                if (Options.Count < 2)
                    throw new ArgumentException(
                        "An MCQ question needs at least two options.");

                if (Options.Count(x => x.IsCorrect) != 1)
                    throw new ArgumentException(
                        "An MCQ question needs exactly one correct option.");

                if (CorrectAnswer.HasValue)
                    throw new ArgumentException(
                        "An MCQ question takes its answer from its options.");
            }
            else if (QuestionType == QuestionType.TF)
            {
                if (Options.Count > 0)
                    throw new ArgumentException(
                        "A true/false question cannot have options.");

                if (!CorrectAnswer.HasValue)
                    throw new ArgumentException(
                        "A true/false question needs the correct answer.");
            }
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

        private static void ValidateQuestionExplain(string? questionExplain)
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