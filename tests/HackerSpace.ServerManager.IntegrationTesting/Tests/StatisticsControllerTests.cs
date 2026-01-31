using FluentAssertions;
using HackerSpace.ServerManager.Core.Features.Users.Commands.CreateUser;
using HackerSpace.ServerManager.Core.Features.ViewModels;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using HackerSpace.ServerManager.Infrastructure;
using HackerSpace.ServerManager.IntegrationTesting.Base;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.IntegrationTesting.Tests
{
    public class StatisticsControllerTests : BaseIntegrationTest
    {
        private static User _fixtureUser = new()
        {
            Id = 665445654,
            AvatarUrl = "Test",
            GlobalName = "Test",
            GuildName = "Test",
            RoleId = 1135488405715812507
        };

        private static Statistics _user_statistics = new()
        {
            Id = _fixtureUser.Id,
            CountOfExperience = 120,
            LastUpdated = DateTime.UtcNow,
            MaxLevel = 1,
            Level = 1,
            MessageCount = 20
        };

        public StatisticsControllerTests(IntegrationTestFactory<Program, PostgreDbContext> factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetAll_ShouldReturn_ListOfUserSummary()
        {
            var client = Factory.CreateClient();
            await AddFixtureUserToDB();

            var response = await client.GetAsync("/api/statistics");
            var result = await response.Content.ReadFromJsonAsync<IEnumerable<StatisticsSummary>>();

            response.EnsureSuccessStatusCode();
            result.Should().NotBeNullOrEmpty();
            result.Count().Should().BeGreaterThan(0);
        }

        private async Task AddFixtureUserToDB()
        {
            using (var scope = Scope)
            {
                var scopedServices = scope.ServiceProvider;
                var unitOfWork = scopedServices.GetRequiredService<IUnitOfWork>();
                var mediator = scopedServices.GetRequiredService<IMediator>();
                var command = await mediator.Send
                    (new CreateUserCommand
                    (new UserInformation(
                        _fixtureUser.Id,
                        _fixtureUser.GlobalName,
                        _fixtureUser.GuildName,
                        _fixtureUser.AvatarUrl,
                        _fixtureUser.RoleId)));               
            }
        }


    }
}
