using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class AcademicYearTests
    {
        private static RegisterStudentDto StudentRequest(
            int acYearId,
            Level level = Level.Primary)
        {
            return new RegisterStudentDto
            {
                FirstName = "Omar",
                LastName = "Hany",
                PhoneNumber = "01100000001",
                Email = "omar@modrsina.test",
                Password = "Password1!",
                Country = "EG",
                ParentPhoneNumber = "01100000002",
                level = level,
                AcYearId = acYearId
            };
        }

        [Fact]
        public async Task GetAll_ReturnsMostRecentFirst()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            var first = await services.AcademicYearService.CreateAsync(
                new CreateAcademicYearDto
                {
                    Title = "Grade 1",
                    Level = Level.Primary
                });

            var second = await services.AcademicYearService.CreateAsync(
                new CreateAcademicYearDto
                {
                    Title = "Grade 2",
                    Level = Level.Primary
                });

            var result = await services.AcademicYearService.GetAllAsync();

            Assert.Equal(2, result.Count);
            Assert.Equal(second.Id, result[0].Id);
            Assert.Equal(first.Id, result[1].Id);
        }

        [Fact]
        public async Task Create_StoresAcademicYear()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            var result = await services.AcademicYearService.CreateAsync(
                new CreateAcademicYearDto
                {
                    Title = "  Grade 3  ",
                    Level = Level.Preparatory
                });

            Assert.True(result.Id > 0);
            Assert.Equal("Grade 3", result.Title);
            Assert.Equal(Level.Preparatory, result.Level);
            Assert.Single(db.Context.Set<AcYear>());
        }

        [Fact]
        public async Task Create_RejectsTeacher()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.AcademicYearService.CreateAsync(
                    new CreateAcademicYearDto
                    {
                        Title = "Grade 4",
                        Level = Level.Primary
                    }));

            Assert.Empty(db.Context.Set<AcYear>());
        }

        [Fact]
        public async Task Create_RejectsEmptyTitle()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.AcademicYearService.CreateAsync(
                    new CreateAcademicYearDto
                    {
                        Title = "   ",
                        Level = Level.Primary
                    }));

            Assert.Empty(db.Context.Set<AcYear>());
        }

        [Fact]
        public async Task Create_RejectsInvalidLevel()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.AcademicYearService.CreateAsync(
                    new CreateAcademicYearDto
                    {
                        Title = "Grade 5",
                        Level = (Level)99
                    }));

            Assert.Empty(db.Context.Set<AcYear>());
        }

        [Fact]
        public async Task Update_ChangesTitleAndLevel()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            var created = await services.AcademicYearService.CreateAsync(
                new CreateAcademicYearDto
                {
                    Title = "Grade 6",
                    Level = Level.Primary
                });

            var updated = await services.AcademicYearService.UpdateAsync(
                created.Id,
                new UpdateAcademicYearDto
                {
                    Title = "Grade 6 Prep",
                    Level = Level.Secondary
                });

            Assert.Equal("Grade 6 Prep", updated.Title);
            Assert.Equal(Level.Secondary, updated.Level);

            var stored = await db.AcYears.GetByIdAsync(created.Id);
            Assert.Equal("Grade 6 Prep", stored!.Title);
            Assert.Equal(Level.Secondary, stored.Level);
        }

        [Fact]
        public async Task Update_RejectsInvalidLevel()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            var created = await services.AcademicYearService.CreateAsync(
                new CreateAcademicYearDto
                {
                    Title = "Grade 7",
                    Level = Level.Primary
                });

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.AcademicYearService.UpdateAsync(
                    created.Id,
                    new UpdateAcademicYearDto
                    {
                        Title = "Grade 7",
                        Level = (Level)42
                    }));
        }

        [Fact]
        public async Task Update_ThrowsWhenMissing()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                services.AcademicYearService.UpdateAsync(
                    999,
                    new UpdateAcademicYearDto
                    {
                        Title = "Grade 8",
                        Level = Level.Primary
                    }));
        }

        [Fact]
        public async Task Delete_RemovesAcademicYear()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            var created = await services.AcademicYearService.CreateAsync(
                new CreateAcademicYearDto
                {
                    Title = "Grade 9",
                    Level = Level.Secondary
                });

            await services.AcademicYearService.DeleteAsync(created.Id);

            Assert.Empty(db.Context.Set<AcYear>());
        }

        [Fact]
        public async Task Delete_RejectsYearUsedByStudents()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var student = await db.AddStudentAsync();
            var services = new TestServices(db, admin.Id);

            await Assert.ThrowsAsync<ConflictException>(() =>
                services.AcademicYearService.DeleteAsync(student.AcYearId));

            Assert.Single(db.Context.Set<AcYear>());
        }

        [Fact]
        public async Task Delete_RejectsTeacher()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var teacher = await db.AddTeacherAsync();
            var adminServices = new TestServices(db, admin.Id);
            var teacherServices = new TestServices(db, teacher.Id);

            var created = await adminServices.AcademicYearService.CreateAsync(
                new CreateAcademicYearDto
                {
                    Title = "Grade 10",
                    Level = Level.Secondary
                });

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                teacherServices.AcademicYearService.DeleteAsync(created.Id));

            Assert.Single(db.Context.Set<AcYear>());
        }

        [Fact]
        public async Task Delete_ThrowsWhenMissing()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                services.AcademicYearService.DeleteAsync(999));
        }

        [Fact]
        public async Task RegisterStudent_RejectsUnknownAcademicYear()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.AccountService.RegisterStudentAsync(
                    StudentRequest(999)));

            Assert.Empty(db.Context.students);
        }

        [Fact]
        public async Task RegisterStudent_RejectsAcademicYearOfAnotherLevel()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            var created = await services.AcademicYearService.CreateAsync(
                new CreateAcademicYearDto
                {
                    Title = "Grade 11",
                    Level = Level.Primary
                });

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.AccountService.RegisterStudentAsync(
                    StudentRequest(created.Id, Level.Secondary)));

            Assert.Empty(db.Context.students);
        }

        [Fact]
        public async Task RegisterStudent_AcceptsExistingAcademicYear()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            var created = await services.AcademicYearService.CreateAsync(
                new CreateAcademicYearDto
                {
                    Title = "Grade 12",
                    Level = Level.Secondary
                });

            var result = await services.AccountService.RegisterStudentAsync(
                StudentRequest(created.Id, Level.Secondary));

            Assert.True(result);
            Assert.Single(db.Context.students);
        }
    }
}
