// using FluentAssertions;
// using HackerSpace.ServerManager.Core.Features;
// using HackerSpace.ServerManager.Core.Features.ViewModels;
// using HackerSpace.ServerManager.Infrastructure;
// using HackerSpace.ServerManager.IntegrationTesting.Base;
// using HackerSpace.ServerManager.IntegrationTesting.FixtureDataStorage;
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
// public class StoreControllerTests : BaseIntegrationTest
// {
//     public StoreControllerTests(IntegrationTestFactory<Program, PostgreDbContext> factory) : base(factory)
//     {
//     }
//
//     [Fact]
//     public async Task AddItemToTheStore_ShouldReturn_ItemInTheStore()
//     {
//         var client = Factory.CreateClient();
//         client.DefaultRequestHeaders.Authorization =
//             new AuthenticationHeaderValue(scheme: "TestScheme");
//
//         await FixtureItemStorage.CreateFixtureItemInDb(Factory.Services);
//
//         var command = new AddItemToTheStoreCommand(FixtureItemStorage.FixtureItem.Id, "Test", 100, QuantityToBuy: 10);
//
//         var response = await client.PostAsJsonAsync<AddItemToTheStoreCommand>("/api/store/add-item", command);
//         var result = await response.Content.ReadFromJsonAsync<ItemInTheStore>();
//
//         response.EnsureSuccessStatusCode();
//         result.Should().NotBeNull();
//         result.ItemId.Should().Be(FixtureItemStorage.FixtureItem.Id);
//     }
//
//     [Fact]
//     public async Task DeleteItemFromTheStore_ShouldReturn_Not0AndNotNull()
//     {
//         var client = Factory.CreateClient(); 
//         client.DefaultRequestHeaders.Authorization =
//             new AuthenticationHeaderValue(scheme: "TestScheme");
//
//         await FixtureItemStorage.CreateFixtureItemInDb(Factory.Services);
//         var createdItemStore = await FixtureStoreStorage.CreateFixtureItemStoreInDb(Factory.Services);
//
//         var response = await client.DeleteAsync($"/api/store/delete-item/{createdItemStore.Id}");
//         var result = await response.Content.ReadFromJsonAsync<ulong>();
//
//         response.EnsureSuccessStatusCode();
//         result.Should().NotBe(0);
//         result.Should().Be(createdItemStore.Id);    
//     }
// }
