using Calabonga.PagedListCore;

namespace HackerSpace.ServerManager.Core.Features.ViewModels;

public record ItemsView
{
    public ItemsView(IPagedList<ItemDetails> items)
    {
        Items = items;
        LastUpdate = DateTime.UtcNow;
    }
    
    public IPagedList<ItemDetails> Items { get; init; }
    public DateTime LastUpdate { get; init; }
}