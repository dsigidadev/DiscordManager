// using HackerSpace.ServerManager.Domain;
// using HackerSpace.ServerManager.Domain.Entities;
// using HackerSpace.ServerManager.Domain.Interfaces;
// using HackerSpace.ServerManager.Infrastructure;
// using HackerSpace.ServerManager.Infrastructure.Repository;
// using Microsoft.Extensions.DependencyInjection;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
//
// namespace HackerSpace.ServerManager.IntegrationTesting.FixtureDataStorage;
//
// public class FixtureItemStorage
// {
//     public static Item FixtureItem = new Item()
//     {
//         Id = 0101,
//         CanBeSold = false,
//         Description = "Test",
//         Rarity = Rarity.Common,
//         IconUrl = "Test645",
//         SellingPrice = 0,
//         Title = "Test",
//         Type = "Test"
//     };
//
//
//     public static Item CanSoldFixtureItem = new Item()
//     {
//         Id = 1002,
//         CanBeSold = true,
//         Description = "Test",
//         Rarity = Rarity.Common,
//         IconUrl = "Test",
//         SellingPrice = 10,
//         Title = "Test",
//         Type = "Test"
//     };
//
//     public static async Task<Item> CreateFixtureItemInDb(IServiceProvider service)
//     {
//         using (var scope = service.CreateScope())
//         {
//             var scopedServices = scope.ServiceProvider;
//             var unitOfWork = scopedServices.GetRequiredService<IUnitOfWork>();
//             var repository = unitOfWork.GetRepository<Item>();
//             await repository.InsertAsync(FixtureItem);
//             await unitOfWork.SaveChangesAsync();
//             return FixtureItem;
//         }
//     }
// }
