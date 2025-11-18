using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Repositories;
using dms.Domain.Commons;
using Microsoft.EntityFrameworkCore;

namespace dms.Persistence.Repositories
{
    public class EFRepository<T> : IRepository<T> where T : Entity
    {
        private readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;


        public EFRepository(ApplicationDbContext context)
        {
            if (context is null)
                throw new ArgumentNullException(nameof(context));
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async virtual Task CreateAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
        }

        public async virtual Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await GetAsync(id, cancellationToken);
            if (entity is null)
                throw new KeyNotFoundException($"Entity of type {typeof(T).Name} with id {id} not found.");

            _dbSet.Remove(entity);
        }

        public async virtual Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet.ToListAsync(cancellationToken);
        }

        public async virtual Task<T?> GetAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FindAsync(id, cancellationToken);
        }

        public virtual Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            _dbSet.Update(entity);
            var sql = _dbSet.ToQueryString();
            return Task.CompletedTask;
        }

        public async virtual Task CreateAllAsync(List<T> entityList, CancellationToken cancellationToken = default)
        {
            foreach (var entity in entityList)
            {
                await _dbSet.AddAsync(entity, cancellationToken);
            }
        }
        public virtual Task UpdateAllAsync(List<T> entityList, CancellationToken cancellationToken = default)
        {
            foreach (var entity in entityList)
            {
                 _dbSet.Update(entity);
            }
            return Task.CompletedTask;
        }
    }
}
