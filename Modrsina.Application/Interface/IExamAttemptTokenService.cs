using System;

namespace Modrsina.Application.Interface
{
    public interface IExamAttemptTokenService
    {
        string Create(ExamAttemptTicket ticket);

        ExamAttemptTicket? Read(string token);
    }

    public class ExamAttemptTicket
    {
        public int ExamId { get; set; }
        public int StudentId { get; set; }
        public DateTimeOffset? ExpiresAt { get; set; }
    }
}
