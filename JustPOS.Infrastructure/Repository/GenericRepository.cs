using JustPOS.Application.Exceptions;
using JustPOS.Domain.RepositoryInterface;
using JustPOS.Infrastructure.Persistence.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace JustPOS.Infrastructure.Repository
{
    public class GenericRepository<TDomain, TEntity>(JustPOSDbContext dbContext)
        : IGenericRepository<TDomain>
        where TDomain : class
        where TEntity : BaseEntity
    {
        // The table for this entity, also used by child repositories
        protected DbSet<TEntity> Entities => dbContext.Set<TEntity>();

        public async Task<TDomain?> GetByIdAsync(object id)
        {
            var entity = await Entities.FindAsync(id);
            return entity?.Adapt<TDomain>();
        }

        public async Task<IEnumerable<TDomain>> GetAllAsync()
        {
            return await Entities
                .AsNoTracking()
                .ProjectToType<TDomain>()
                .ToListAsync();
        }

        public async Task AddAsync(TDomain domain)
        {
            // Nothing is saved until CommitAsync is called
            await Entities.AddAsync(domain.Adapt<TEntity>());
        }

        public async Task<int> CommitAsync()
        {
            try
            {
                return await dbContext.SaveChangesAsync();
            }
            // 2601 and 2627 are SQL Server's duplicate key errors
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                throw new DuplicateRecordException(ex);
            }
        }

        public async Task<bool> UpdateAsync(object id, TDomain domain)
        {
            var entity = await Entities.FindAsync(id);
            if (entity is null)
            {
                return false;
            }

            // Copies onto the tracked entity, so only changed values are updated
            domain.Adapt(entity);
            return true;
        }
    }
}