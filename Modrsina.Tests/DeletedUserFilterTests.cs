using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Filters;
using Modrsina.Infrastructure.ServiceImplementation;
using Xunit;

namespace Modrsina.Tests
{
    public class DeletedUserFilterTests
    {
        private static ClaimsPrincipal SignedIn(int userId)
        {
            return new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) },
                "test"));
        }

        private static ActionExecutingContext CreateContext(ClaimsPrincipal user)
        {
            var actionContext = new ActionContext(
                new DefaultHttpContext { User = user },
                new RouteData(),
                new ActionDescriptor());

            return new ActionExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                new Dictionary<string, object?>(),
                new object());
        }

        private static Task<ActionExecutedContext> Passed(
            ActionExecutingContext context)
        {
            return Task.FromResult(new ActionExecutedContext(
                context,
                new List<IFilterMetadata>(),
                new object()));
        }

        [Fact]
        public async Task DeletedUser_IsRejected()
        {
            await using var db = new TestDatabase();
            var student = await db.AddStudentAsync();
            student.ToggleDeleteUser();
            await db.Context.SaveChangesAsync();

            var filter = new DeletedUserFilter(
                new UserAccessService(db.Users),
                new FakeJwtTokenService(student.Id));

            var context = CreateContext(SignedIn(student.Id));

            await filter.OnActionExecutionAsync(context, () => Passed(context));

            var result = Assert.IsType<ObjectResult>(context.Result);
            Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
        }

        [Fact]
        public async Task ActiveUser_IsAllowed()
        {
            await using var db = new TestDatabase();
            var student = await db.AddStudentAsync();

            var filter = new DeletedUserFilter(
                new UserAccessService(db.Users),
                new FakeJwtTokenService(student.Id));

            var context = CreateContext(SignedIn(student.Id));
            var executed = false;

            await filter.OnActionExecutionAsync(context, () =>
            {
                executed = true;
                return Passed(context);
            });

            Assert.True(executed);
            Assert.Null(context.Result);
        }

        [Fact]
        public async Task AnonymousRequest_IsAllowed()
        {
            await using var db = new TestDatabase();

            var filter = new DeletedUserFilter(
                new UserAccessService(db.Users),
                new FakeJwtTokenService(0));

            var context = CreateContext(new ClaimsPrincipal(new ClaimsIdentity()));
            var executed = false;

            await filter.OnActionExecutionAsync(context, () =>
            {
                executed = true;
                return Passed(context);
            });

            Assert.True(executed);
            Assert.Null(context.Result);
        }
    }

    public class DeletedUserFilterRegistrationTests
        : IClassFixture<WebApplicationFactory<Modrsina.Program>>
    {
        private readonly WebApplicationFactory<Modrsina.Program> _factory;

        public DeletedUserFilterRegistrationTests(
            WebApplicationFactory<Modrsina.Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public void Filter_RunsOnEveryController()
        {
            var options = _factory.Services
                .GetRequiredService<IOptions<MvcOptions>>()
                .Value;

            Assert.Contains(options.Filters, filter =>
                filter is ServiceFilterAttribute serviceFilter &&
                serviceFilter.ServiceType == typeof(DeletedUserFilter));
        }
    }
}
