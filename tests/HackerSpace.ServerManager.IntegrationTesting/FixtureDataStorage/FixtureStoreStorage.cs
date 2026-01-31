// using HackerSpace.ServerManager.Domain;
// using HackerSpace.ServerManager.Domain.Entities;
// using HackerSpace.ServerManager.Domain.Interfaces;
// using HackerSpace.ServerManager.IntegrationTesting.FixtureDataStorage;
// using Microsoft.Extensions.DependencyInjection;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
//
// namespace HackerSpace.ServerManager.IntegrationTesting;
//
// public class FixtureStoreStorage
// {
//     public static Store StoreItem = new Store()
//     {
//         ItemId = FixtureItemStorage.FixtureItem.Id,
//         AdditionalDescription = "test",
//         LimitationsId = 1,
//         Price = 15,
//         QuantityToBuy = 1
//     };
//
//     public static async Task<Store> CreateFixtureItemStoreInDb(IServiceProvider service)
//     {
//         using (var scope = service.CreateScope())
//         {
//             var scopedServices = scope.ServiceProvider;
//             var unitOfWork = scopedServices.GetRequiredService<IUnitOfWork>();
//             var repository = unitOfWork.GetRepository<Store>();
//             await repository.InsertAsync(StoreItem);
//             await unitOfWork.SaveChangesAsync();
//             return StoreItem;
//         }
//     }
// }
