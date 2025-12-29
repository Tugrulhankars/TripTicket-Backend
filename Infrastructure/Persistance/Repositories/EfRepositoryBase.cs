using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistance.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Infrastructure.Persistance.Repositories;

public class EfRepositoryBase<TEntity, TEntityId> :IAsyncRepository<TEntity, TEntityId>
    where TEntity:class, new()
{
    private readonly AppDbContext _context;
    public EfRepositoryBase(AppDbContext context)
    {
        _context = context;
    }
    public async Task<TEntity> AddAsync(TEntity entity)
    {
        await _context.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        bool entity = await _context.Set<TEntity>().AnyAsync(predicate);
        return entity;
    }

    public async Task<TEntity> DeleteAsync(TEntity entity)
    {
        _context.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<ICollection<Bus>> GetAllAsync(
     Expression<Func<Bus, bool>>? predicate = null,
     Func<IQueryable<Bus>, IOrderedQueryable<Bus>>? orderBy = null,
     Func<IQueryable<Bus>, IIncludableQueryable<Bus, object>>? include = null,
     CancellationToken cancellationToken = default)
    {
        IQueryable<Bus> query = _context.Set<Bus>();

        if (predicate != null)
            query = query.Where(predicate);

        if (include != null)
            query = include(query);

        if (orderBy != null)
            query = orderBy(query);

        return await query.ToListAsync(cancellationToken); // ✅ EF DbSet üzerinde async
    }



    //public IQueryable<TEntity> Query() => _context.Set<TEntity>();
    public IQueryable<TEntity> Query()
    {
        return _context.Set<TEntity>(); // EF6 DbSet<TEntity> döndürmeli
    }


    public async Task<TEntity> GetAsync(Expression<Func<TEntity, bool>> predicate, Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null, CancellationToken cancellationToken = default)
    {
        return await _context.Set<TEntity>().Where(predicate).FirstAsync();
    }

    public async Task<TEntity> UpdateAsync(TEntity entity)
    {
        _context.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }
}
