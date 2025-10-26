using Microsoft.EntityFrameworkCore;
using WebApiWithUnitTest.Data;
using WebApiWithUnitTest.Entities;
using WebApiWithUnitTest.Models;

namespace WebApiWithUnitTest.Repositories
{
    public interface IValuesRepository
    {
        Task<IEnumerable<Value>> GetAllAsync();
        Task<Value?> GetByIdAsync(Guid id);
        Task<Guid> AddAsync(Value entity);
        Task UpdateAsync(Value entity);
        Task DeleteAsync(Value entity);
    }

    public class ValuesRepository : IValuesRepository
    {
        private readonly AppDbContext _context;

        public ValuesRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Value>> GetAllAsync()
        {
            try
            {
                return await _context.Values.ToListAsync();
            }
            catch
            {
                throw;
            }
        }

        public async Task<Value?> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.Values.FindAsync(id);
            }
            catch
            {
                throw;
            }
        }

        public async Task<Guid> AddAsync(Value entity)
        {
            try
            {
                _context.Values.Add(entity);
                await _context.SaveChangesAsync();
                return entity.Id;
            }
            catch
            {
                throw;
            }
        }

        public async Task UpdateAsync(Value entity)
        {
            try
            {
                _context.Values.Update(entity);
                await _context.SaveChangesAsync();
            }
            catch
            {
                throw;
            }
        }

        public async Task DeleteAsync(Value entity)
        {
            try
            {
                _context.Values.Remove(entity);
                await _context.SaveChangesAsync();
            }
            catch
            {
                throw;
            }
        }
    }
}
