using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistance.Repositories;

public interface IAsyncRepository<TEntity,TEntityId>
{
    Task<TEntity> GetAsync(Expression<Func<TEntity,bool>> predicate,
        Func<IQueryable<TEntity>,IIncludableQueryable<TEntity,object>>? include=null,
        CancellationToken cancellationToken=default);

    Task<ICollection<Bus>> GetAllAsync(
     Expression<Func<Bus, bool>>? predicate = null,
     Func<IQueryable<Bus>, IOrderedQueryable<Bus>>? orderBy = null,
     Func<IQueryable<Bus>, IIncludableQueryable<Bus, object>>? include = null,
     CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(
        Expression<Func<TEntity,bool>>? predicate=null,
        CancellationToken cancellationToken=default);

    Task<TEntity> AddAsync(TEntity entity);
    Task<TEntity> UpdateAsync(TEntity entity);
    Task<TEntity> DeleteAsync(TEntity entity);
}
