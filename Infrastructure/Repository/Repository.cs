using Core.Contracts.Infrastructure;
using Core.Entities;
using Infrastructure.Persistance.Migrations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository
{
    public class Repository<T>(AppDbContext dbContext) : IRepository<T> where T : class
    {
        public async Task AddAsync(T entity)
        {
           await dbContext.AddAsync(entity);
        }

        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await dbContext.AddRangeAsync(entities);
        }

        public void Delete(T entity)
        {
             dbContext.Remove(entity);
        }
        public void DeleteRange(IEnumerable<T> entities)
        {
            dbContext.Remove(entities);
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await dbContext.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task<T?> GetByIdAsync<TId>(TId id) where TId : notnull
        {
            return await dbContext.Set<T>().FindAsync(id);
        }

        public void Update(T entity)
        {
         dbContext.Update(entity);
        }
    }
}
