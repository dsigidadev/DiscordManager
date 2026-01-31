using HackerSpace.ServerManager.Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace HackerSpace.ServerManager.Domain.Interfaces;
public interface IUnitOfWork
{
    Task<bool> Commit();
    IRepository<TEntity> GetRepository<TEntity>() where TEntity : Identity;
    object GetRepository(Type type);
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransaction();
    Task<IDbContextTransaction> BeginTransactionAsync(bool useIfExists = false);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
