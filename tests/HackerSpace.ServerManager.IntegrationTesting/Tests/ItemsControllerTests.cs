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
// public class ItemsControllerTests : BaseIntegrationTest
// {
//     public ItemsControllerTests(IntegrationTestFactory<Program, PostgreDbContext> factory) : base(factory)
//     {
//     }
//
//     [Fact]
//     public async Task Create_ShouldReturn_ItemId()
//     {
//         var client = Factory.CreateClient();
//         client.DefaultRequestHeaders.Authorization =
//             new AuthenticationHeaderValue(scheme: "TestScheme");
//
//         ItemInformatons item = new ItemInformatons
//         {
//             Id = FixtureItemStorage.FixtureItem.Id,
//             Title = FixtureItemStorage.FixtureItem.Title,
//             Description = FixtureItemStorage.FixtureItem.Description,
//             CanBeSold = FixtureItemStorage.FixtureItem.CanBeSold,
//             Rarity = FixtureItemStorage.FixtureItem.Rarity,
//             SellingPrice = FixtureItemStorage.FixtureItem.SellingPrice,
//             Type = FixtureItemStorage.FixtureItem.Type
//         };
//
//         var response = await client.PostAsJsonAsync<ItemInformatons>("/api/item", item);
//         var result = await response.Content.ReadFromJsonAsync<ulong>();
//
//         response.EnsureSuccessStatusCode();
//         result.Should().Be(item.Id);
//     }
//
//
//     [Fact]
//     public async Task Delete_ShouldReturn_ItemId()
//     {
//         var client = Factory.CreateClient();
//         client.DefaultRequestHeaders.Authorization =
//             new AuthenticationHeaderValue(scheme: "TestScheme");
//
//         var item = await FixtureItemStorage.CreateFixtureItemInDb(Factory.Services);
//         
//         var response = await client.DeleteAsync($"/api/item/{FixtureItemStorage.FixtureItem.Id}");
//         var result = await response.Content.ReadFromJsonAsync<ulong>();
//
//         response.EnsureSuccessStatusCode();
//         result.Should().Be(item.Id);
//     }
//
//     [Fact]
//     public async Task GetAll_ShouldReturn_ListOfItems()
//     {
//         var client = Factory.CreateClient();
//         client.DefaultRequestHeaders.Authorization =
//             new AuthenticationHeaderValue(scheme: "TestScheme");
//
//         var item = await FixtureItemStorage.CreateFixtureItemInDb(Factory.Services);
//
//         var response = await client.GetAsync($"/api/items");
//         var result = await response.Content.ReadFromJsonAsync<IEnumerable<ItemInformatons>>();
//
//         response.EnsureSuccessStatusCode();
//         result.Should().NotBeNull(); 
//         result.Count().Should().BeGreaterThan(0);
//     }
// }
