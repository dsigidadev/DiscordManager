using FluentAssertions;
using HackerSpace.ServerManager.Core.Features.ViewModels;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Infrastructure;
using HackerSpace.ServerManager.IntegrationTesting.Base;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.IntegrationTesting.Tests;

public class ServerRolesContollerTests : IClassFixture<IntegrationTestFactory<Program, PostgreDbContext>>
{
    private readonly IntegrationTestFactory<Program, PostgreDbContext> _factory;

    public ServerRolesContollerTests(IntegrationTestFactory<Program, PostgreDbContext> factory) => _factory = factory;

    [Fact]
    public async Task GetAll_ShouldReturn_ListOfRoles()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(scheme: "TestScheme");

        var response = await client.GetAsync("/api/roles");
        var result = await response.Content.ReadFromJsonAsync<IEnumerable<ServerRoleInfo>>();

        response.EnsureSuccessStatusCode();
        result.Should().NotBeNullOrEmpty();
        result.Count().Should().BeGreaterThan(0);  
    }

    [Fact]
    public async Task Create_ShouldReturn_RoleId()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(scheme: "TestScheme");
        
        ServerRoleInfo role = new ServerRoleInfo(4523423423, "Test", 10);

        var response = await client.PostAsJsonAsync<ServerRoleInfo>("/api/role", role);
        var result = await response.Content.ReadFromJsonAsync<ulong>();
      
        response.EnsureSuccessStatusCode();
        result.Should().Be(role.Id);
    }

    [Fact]
    public async Task Delete_ShouldReturn_RoleId()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(scheme: "TestScheme");
        
        ServerRole role = new(4523423423, "Test", 5, "<:nnnnnnnn:1142433100312358964>");
        using (var scope = _factory.Services.CreateScope())
        {
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<PostgreDbContext>();
            db.Set<ServerRole>().Add(role);
            db.SaveChanges();
        }

        var response = await client.DeleteAsync($"/api/role/{role.Id}");
        var result = await response.Content.ReadFromJsonAsync<ulong>();


        response.EnsureSuccessStatusCode();
        result.Should().Be(role.Id);
    }
}

