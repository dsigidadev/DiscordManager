using FluentAssertions;
using HackerSpace.ServerManager.Core.Features.Users.Commands.CreateUser;
using HackerSpace.ServerManager.Core.Features.ViewModels;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using HackerSpace.ServerManager.Infrastructure;
using HackerSpace.ServerManager.IntegrationTesting.Base;
using HackerSpace.ServerManager.Web.Common.Constants;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace HackerSpace.ServerManager.IntegrationTesting.Tests;

public class UsersControllerTests : BaseIntegrationTest
{ 
    private User _fixtureUser = new()
    {
        Id = 665445654,
        AvatarUrl = "Test",
        GlobalName = "Test",
        GuildName = "Test",
        RoleId = 1135488405715812507
    };

    public UsersControllerTests
        (IntegrationTestFactory<Program, PostgreDbContext> factory) : base(factory) { }

    [Fact]
    public async Task GetAll_ShouldReturn_ListOfUserSummary()
    {
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(scheme: "TestScheme");
        await AddFixtureUserToDB();

        var response = await client.GetAsync("/api/users");
        var result = await response.Content.ReadFromJsonAsync<IEnumerable<UserSummary>>();

        response.EnsureSuccessStatusCode();
        result.Should().NotBeNullOrEmpty();
        result.Count().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetPagedUsers_ShouldReturn_PagedList()
    {
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(scheme: "TestScheme");
        await AddFixtureUserToDB(1432);
        await AddFixtureUserToDB(2432);
        await AddFixtureUserToDB(3432);
        await AddFixtureUserToDB(4432);
        await AddFixtureUserToDB(5432);
        await AddFixtureUserToDB(6432);
        await AddFixtureUserToDB(7432);

        var response = await client.GetAsync("/api/user?pageNumber=2&pageSize=4");
        var result = await response.Content.ReadFromJsonAsync<IEnumerable<StatisticsSummary>>();

        response.EnsureSuccessStatusCode();
        result.Should().NotBeNullOrEmpty();
        result.Count().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetUserById_ShouldReturn_ValidUser()
    {
        var client = Factory.CreateClient();
        await AddFixtureUserToDB();
        var response = await client.GetAsync($"/api/user/{_fixtureUser.Id}");
        var result = await response.Content.ReadFromJsonAsync<UserSummary>();

        response.EnsureSuccessStatusCode();
        result.Should().NotBeNull();
        result.Id.Should().Be(_fixtureUser.Id); 
    }

    [Fact]
    public async Task Create_ShouldReturn_CreatedUserId()
    {
        var client = Factory.CreateClient();
        var apiKey = await AddFixtureApiKey();
        client.DefaultRequestHeaders.Add(AuthConstant.ApiKeyHeaderName, apiKey);

        UserInformation user = new(
            _fixtureUser.Id, _fixtureUser.GlobalName, _fixtureUser.GuildName, _fixtureUser.AvatarUrl, _fixtureUser.RoleId);

        var response = await client.PostAsJsonAsync<UserInformation>("/api/user", user);
        var result = await response.Content.ReadFromJsonAsync<ulong>();

        response.EnsureSuccessStatusCode();
        result.Should().Be(_fixtureUser.Id);
    }

    private async Task AddFixtureUserToDB(ulong id = 545454254324)
    {
        using (var scope = Scope)
        {
            var scopedServices = scope.ServiceProvider;
            var unitOfWork = scopedServices.GetRequiredService<IUnitOfWork>();
            var mediator = scopedServices.GetRequiredService<IMediator>();
            var command = await mediator.Send
                (new CreateUserCommand
                (new UserInformation(
                    id,
                    _fixtureUser.GlobalName, 
                    _fixtureUser.GuildName, 
                    _fixtureUser.AvatarUrl, 
                    _fixtureUser.RoleId)));
        }
    }

}