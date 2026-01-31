using ErrorOr;

namespace HackerSpace.ServerManager.Core.Common.Interfaces;

public interface IInventoryService
{
    Task<ErrorOr<int>> AddItemAsync(ulong inventoryId, ulong itemId, int count);
}