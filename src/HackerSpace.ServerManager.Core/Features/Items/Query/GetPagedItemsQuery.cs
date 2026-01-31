using Calabonga.PagedListCore;
using HackerSpace.ServerManager.Domain;
using HackerSpace.ServerManager.Domain.Interfaces;

namespace HackerSpace.ServerManager.Core.Features;

public record GetPagedItemsQuery(int PageNumbed = 0, int PageSize = 10) 
    : IRequest<IPagedList<ItemDetails>>;

public sealed class GetItemsQueryHandler 
    : BaseFeature<Item>, IRequestHandler<GetPagedItemsQuery, IPagedList<ItemDetails>>
{
    public GetItemsQueryHandler(IUnitOfWork unitOfWork)
        : base(unitOfWork)
    {
    }

    public async Task<IPagedList<ItemDetails>> Handle(
        GetPagedItemsQuery request, CancellationToken cancellationToken)
    {
        var items = await Repository.GetPagedListAsync(
            selector: i => ItemDetails.FromItem(i),
            pageIndex: request.PageNumbed, 
            pageSize: request.PageSize,
            orderBy: o => o.OrderBy(e => e.Type.Value),
            cancellationToken: cancellationToken);
        return items;
    }
}
