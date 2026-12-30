BEGIN TRANSACTION;
GO

ALTER TABLE [Courses] ADD [Level] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261228170130_AddCourseLevel', N'8.0.31');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF COL_LENGTH('users', 'IsDeleted') IS NULL ALTER TABLE [users] ADD [IsDeleted] bit NOT NULL DEFAULT 0;
GO

ALTER TABLE [Plans] ADD [DurationInDays] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261228170614_AddPlanDuration', N'8.0.31');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [questions] ADD [CorrectAnswer] bit NULL;
GO

CREATE TABLE [QuestionOptions] (
    [Id] int NOT NULL IDENTITY,
    [Text] nvarchar(max) NOT NULL,
    [IsCorrect] bit NOT NULL,
    [QuestionId] int NOT NULL,
    CONSTRAINT [PK_QuestionOptions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_QuestionOptions_questions_QuestionId] FOREIGN KEY ([QuestionId]) REFERENCES [questions] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_QuestionOptions_QuestionId] ON [QuestionOptions] ([QuestionId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261228170953_AddQuestionOptions', N'8.0.31');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [ExamAttempts] (
    [Id] int NOT NULL IDENTITY,
    [PublicId] uniqueidentifier NOT NULL,
    [ExamId] int NOT NULL,
    [StudentId] int NOT NULL,
    [SubmittedAt] datetime2 NOT NULL,
    [Score] int NOT NULL,
    [TotalMarks] int NOT NULL,
    [IsGraded] bit NOT NULL,
    CONSTRAINT [PK_ExamAttempts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ExamAttempts_Exam_ExamId] FOREIGN KEY ([ExamId]) REFERENCES [Exam] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ExamAttempts_users_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [users] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [StudentAnswers] (
    [Id] int NOT NULL IDENTITY,
    [AttemptId] int NOT NULL,
    [QuestionId] int NOT NULL,
    [SelectedOptionId] int NULL,
    [TrueFalseAnswer] bit NULL,
    [IsCorrect] bit NOT NULL,
    [AwardedDegree] int NOT NULL,
    CONSTRAINT [PK_StudentAnswers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StudentAnswers_ExamAttempts_AttemptId] FOREIGN KEY ([AttemptId]) REFERENCES [ExamAttempts] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_StudentAnswers_questions_QuestionId] FOREIGN KEY ([QuestionId]) REFERENCES [questions] ([Id]) ON DELETE NO ACTION
);
GO

CREATE INDEX [IX_ExamAttempts_ExamId] ON [ExamAttempts] ([ExamId]);
GO

CREATE INDEX [IX_ExamAttempts_StudentId] ON [ExamAttempts] ([StudentId]);
GO

CREATE INDEX [IX_StudentAnswers_AttemptId] ON [StudentAnswers] ([AttemptId]);
GO

CREATE INDEX [IX_StudentAnswers_QuestionId] ON [StudentAnswers] ([QuestionId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261228172909_AddExamAttempts', N'8.0.31');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Vedio] ADD [Views] int NOT NULL DEFAULT 0;
GO

CREATE TABLE [CourseCodes] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NOT NULL,
    [CourseId] int NOT NULL,
    [IsActive] bit NOT NULL,
    [Used] bit NOT NULL,
    [UsedAt] datetime2 NULL,
    [UsedByStudentId] int NULL,
    CONSTRAINT [PK_CourseCodes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CourseCodes_Courses_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [Courses] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [CourseEnrollments] (
    [Id] int NOT NULL IDENTITY,
    [CourseId] int NOT NULL,
    [StudentId] int NOT NULL,
    [EnrolledAt] datetime2 NOT NULL,
    CONSTRAINT [PK_CourseEnrollments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CourseEnrollments_Courses_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [Courses] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_CourseEnrollments_users_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [users] ([Id]) ON DELETE NO ACTION
);
GO

CREATE INDEX [IX_CourseCodes_CourseId] ON [CourseCodes] ([CourseId]);
GO

CREATE INDEX [IX_CourseEnrollments_CourseId] ON [CourseEnrollments] ([CourseId]);
GO

CREATE INDEX [IX_CourseEnrollments_StudentId] ON [CourseEnrollments] ([StudentId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261228215248_AddCourseCodesAndEnrollment', N'8.0.31');
GO

COMMIT;
GO

