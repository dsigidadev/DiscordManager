using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;
using Calabonga.PagedListCore;


namespace HackerSpace.ServerManager.Infrastructure.Repository;

public class Repository<TEntity> : Domain.Interfaces.IRepository<TEntity> where TEntity : Identity
{
    private readonly DbSet<TEntity> _dbSet;
    public Repository(PostgreDbContext context)
        => _dbSet = context.Set<TEntity>();

    public async Task InsertAsync(TEntity entity)
        => await _dbSet.AddAsync(entity);

    public void Delete(TEntity entity)
        => _dbSet.Remove(entity);

    public void Update(TEntity entity)
        => _dbSet.Entry(entity).State = EntityState.Modified;

    public async Task<IEnumerable<TEntity>> GetAllAsync()
        => await _dbSet.ToListAsync();

    public async Task<TEntity?> GetByIdAsync(ulong id)
        => await _dbSet.FindAsync(id);
    
    public Task<IPagedList<TResult>> GetPagedListAsync<TResult>(Expression<Func<TEntity, TResult>> selector,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        int pageIndex = 0,
        int pageSize = 20,
        bool disableTracking = true,
        CancellationToken cancellationToken = default,
        bool ignoreQueryFilters = false,
        bool ignoreAutoIncludes = false)
        where TResult : class
    {
        IQueryable<TEntity> query = _dbSet;

        if (disableTracking)
        {
            query = query.AsNoTracking();
        }

        if (include != null)
        {
            query = include(query);
        }

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        if (ignoreQueryFilters)
        {
            query = query.IgnoreQueryFilters();
        }

        if (ignoreAutoIncludes)
        {
            query = query.IgnoreAutoIncludes();
        }

        return orderBy != null
            ? orderBy(query).Select(selector).ToPagedListAsync(pageIndex, pageSize, 0, cancellationToken)
            : query.Select(selector).ToPagedListAsync(pageIndex, pageSize, 0, cancellationToken);
    }

    public async Task<TEntity?> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool disableTracking = true,
        bool ignoreQueryFilters = false,
        bool ignoreAutoIncludes = false)
    {
        IQueryable<TEntity> query = _dbSet;

        if (disableTracking)
        {
            query = query.AsNoTracking();
        }

        if (include is not null)
        {
            query = include(query);
        }

        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        if (ignoreQueryFilters)
        {
            query = query.IgnoreQueryFilters();
        }

        if (ignoreAutoIncludes)
        {
            query = query.IgnoreAutoIncludes();
        }

        return orderBy is not null
            ? await orderBy(query).FirstOrDefaultAsync()
            : await query.FirstOrDefaultAsync();
    }

    public IQueryable<TEntity> GetQueryable()
        => _dbSet;

    public async Task<IEnumerable<TEntity>> FindAsync
        (Expression<Func<TEntity, bool>> predicate, params Expression<Func<TEntity, object>>[] includes)
    {
        var predicateResult = _dbSet.Where(predicate);
        if (!includes.Any())
            return await predicateResult.ToListAsync();

        foreach (var include in includes)
        {
            predicateResult = predicateResult.Include(include);
        }

        return await predicateResult.ToListAsync();
    }

    public async Task<IEnumerable<TEntity>> GetPagedAsync(
        int pageNumber, 
        int pageSize,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool disableTracking = true)
    {
         var query = _dbSet.OrderBy(item => item.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize);

        if (disableTracking)
        {
            query = query.AsNoTracking();
        }

        if (include is not null)
        {
            query = include(query);
        }

        return orderBy is not null
             ? await orderBy(query).ToListAsync()
             : await query.ToListAsync();
    }
   
    public async Task<IEnumerable<TEntity>> FindAsync
        (Expression<Func<TEntity, bool>> predicate, 
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include,
        bool enableTracking = true)
    {
        IQueryable<TEntity> predicateResult = _dbSet;
        predicateResult.Where(predicate);

        if (include is not null) predicateResult = include(predicateResult);
       if (enableTracking) predicateResult = predicateResult.AsNoTracking();


        return await predicateResult.ToListAsync();
    }

    public async Task<int> CountAsync()
        => await _dbSet.CountAsync();

    public async Task InsertRangeAsync(IEnumerable<TEntity> entities)
        => await _dbSet.AddRangeAsync(entities);

    public async Task<List<TEntity>> Include
        (params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = _dbSet;

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.ToListAsync();
    }
}
