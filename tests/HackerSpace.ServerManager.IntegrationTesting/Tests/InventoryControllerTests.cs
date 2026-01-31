// using FluentAssertions;
// using HackerSpace.ServerManager.Core.Features;
// using HackerSpace.ServerManager.Core.Features.Users.Commands.CreateUser;
// using HackerSpace.ServerManager.Core.Features.ViewModels;
// using HackerSpace.ServerManager.Domain;
// using HackerSpace.ServerManager.Domain.Entities;
// using HackerSpace.ServerManager.Domain.Interfaces;
// using HackerSpace.ServerManager.Infrastructure;
// using HackerSpace.ServerManager.IntegrationTesting.Base;
// using HackerSpace.ServerManager.IntegrationTesting.FixtureDataStorage;
// using HackerSpace.ServerManager.Web.Common.Models;
// using MediatR;
// using Microsoft.Extensions.DependencyInjection;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Net.Http.Headers;
// using System.Net.Http.Json;
// using System.Text;
// using System.Threading.Tasks;
//
// namespace HackerSpace.ServerManager.IntegrationTesting.Tests;
//
// public class InventoryControllerTests : BaseIntegrationTest
// {
//     private static User _fixtureUser = new()
//     {
//         Id = 665445654,
//         AvatarUrl = "Test",
//         GlobalName = "Test",
//         GuildName = "Test",
//         RoleId = 1135488405715812507
//     };
//
//     public InventoryControllerTests(IntegrationTestFactory<Program, PostgreDbContext> factory) : base(factory)
//     {
//     }
//
//
//     [Fact]
//     public async Task AddItemToInventory_ShouldReturn_ItemId()
//     {
//         var client = Factory.CreateClient();
//         client.DefaultRequestHeaders.Authorization =
//            new AuthenticationHeaderValue(scheme: "TestScheme");
//         await AddFixtureUserToDB();
//         await FixtureItemStorage.CreateFixtureItemInDb(Scope.ServiceProvider);
//
//         var command = new AddItemToInventoryCommand(FixtureDataStorage.FixtureItemStorage.FixtureItem.Id, _fixtureUser.Id);
//         var response = await client.PostAsJsonAsync("/api/inventory", command);
//         var result = await response.Content.ReadFromJsonAsync<ItemSummary>();
//
//         response.EnsureSuccessStatusCode();
//     }
//
//     [Fact]
//     public async Task AddItemToInventory_Should_AddItemToInventory_And_Return_2()
//     {
//         var client = Factory.CreateClient();
//         client.DefaultRequestHeaders.Authorization =
//            new AuthenticationHeaderValue(scheme: "TestScheme");
//         await AddFixtureUserToDB();
//         await FixtureItemStorage.CreateFixtureItemInDb(Scope.ServiceProvider);
//         await AddItemToInventory();
//
//         var command = new AddItemToInventoryCommand(FixtureDataStorage.FixtureItemStorage.FixtureItem.Id, _fixtureUser.Id);
//         var response = await client.PostAsJsonAsync("/api/inventory", command);
//         var result = await response.Content.ReadFromJsonAsync<ItemSummary>();
//
//         response.EnsureSuccessStatusCode();
//         result.Count.Should().Be(2);
//     }
//
//     [Fact]
//     public async Task DeleteItemFromInventory_ShouldReturn_ItemSummary_WithCount_0()
//     {
//         var client = Factory.CreateClient();
//         client.DefaultRequestHeaders.Authorization =
//            new AuthenticationHeaderValue(scheme: "TestScheme");
//         await AddFixtureUserToDB();
//         await AddFixtureItem();
//         await AddItemToInventory();
//
//         //var command = new DeleteItemFromInventoryCommand(_fixtureUser.Id, FixtureItemStorage.FixtureItem.Id);
//         var response = await client.DeleteAsync($"/api/inventory/{_fixtureUser.Id}/{FixtureItemStorage.FixtureItem.Id}?count=1");
//         var result = await response.Content.ReadFromJsonAsync<ItemSummary>();
//
//         response.EnsureSuccessStatusCode();
//         result.Count.Should().Be(0);
//         result.State.Should().Be("Deleted");
//     }
//
//
//     [Fact]
//     public async Task GetInventory_ShouldReturn_ItemSummary_WithCount_1()
//     {
//         var client = Factory.CreateClient();
//         client.DefaultRequestHeaders.Authorization =
//            new AuthenticationHeaderValue(scheme: "TestScheme");
//         await AddFixtureUserToDB();
//         await AddFixtureItem();
//         await AddItemToInventory();
//
//         var response = await client.GetAsync($"/api/inventory/{_fixtureUser.Id}");
//         var result = await response.Content.ReadFromJsonAsync<UserInventory>();
//
//         response.EnsureSuccessStatusCode();
//     }
//
//     [Fact]
//     public async Task GetInventory_ShouldReturn_ErrorResponse()
//     {
//         var client = Factory.CreateClient();
//         client.DefaultRequestHeaders.Authorization =
//            new AuthenticationHeaderValue(scheme: "TestScheme");
//         await AddFixtureUserToDB();
//         await AddFixtureItem();
//         await AddItemToInventory();
//
//         var response = await client.GetAsync($"/api/inventory/1");
//         var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
//
//         response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
//     }
//
//
//
//     private async Task AddItemToInventory()
//     {
//         using (var scope = Scope)
//         {
//             var scopedServices = scope.ServiceProvider;
//             var unitOfWork = scopedServices.GetRequiredService<IUnitOfWork>();
//             var mediator = scopedServices.GetRequiredService<IMediator>();
//             var command = new AddItemToInventoryCommand(FixtureDataStorage.FixtureItemStorage.FixtureItem.Id, _fixtureUser.Id);
//             var result = await mediator.Send(command);   
//         }
//     }
//     
//
//     private async Task AddFixtureUserToDB()
//     {
//         using (var scope = Scope)
//         {
//             var scopedServices = scope.ServiceProvider;
//             var unitOfWork = scopedServices.GetRequiredService<IUnitOfWork>();
//             var mediator = scopedServices.GetRequiredService<IMediator>();
//             var command = await mediator.Send
//                 (new CreateUserCommand
//                 (new UserInformation(
//                     _fixtureUser.Id,
//                     _fixtureUser.GlobalName,
//                     _fixtureUser.GuildName,
//                     _fixtureUser.AvatarUrl,
//                     _fixtureUser.RoleId)));
//         }
//     }
//
//     private async Task AddFixtureItem()
//     {
//         using (var scope = Scope)
//         {
//             var scopedServices = scope.ServiceProvider;
//             var unitOfWork = scopedServices.GetRequiredService<IUnitOfWork>();
//             await unitOfWork.GetRepository<Item>().InsertAsync(new Item()
//             {
//                 Id = 0101,
//                 CanBeSold = true,
//                 Description = "Test",
//                 Rarity = Rarity.Common,
//                 SellingPrice = 0,
//                 Title = "Test",
//                 Type = "Test"
//             });
//             await unitOfWork.SaveChangesAsync();
//         }
//     }
// }