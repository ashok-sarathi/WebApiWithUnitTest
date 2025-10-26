using WebApiWithUnitTest.Entities;
using WebApiWithUnitTest.Models;
using WebApiWithUnitTest.Repositories;

namespace WebApiWithUnitTest.Services
{
    public interface IValuesService
    {
        Task<IEnumerable<ValueModel>> GetAllAsync();
        Task<ValueModel?> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(ValueModel model);
        Task<bool> UpdateAsync(Guid id, ValueModel model);
        Task<bool> DeleteAsync(Guid id);
    }

    public class ValuesService : IValuesService
    {
        private readonly IValuesRepository _repository;

        public ValuesService(IValuesRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ValueModel>> GetAllAsync()
        {
            try
            {
                var entities = await _repository.GetAllAsync();
                return entities.Select(v => new ValueModel
                {
                    Id = v.Id,
                    Type = v.Type,
                    IsActive = v.IsActive
                });
            }
            catch
            {
                throw;
            }
        }

        public async Task<ValueModel?> GetByIdAsync(Guid id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null) return null;
                return new ValueModel
                {
                    Id = entity.Id,
                    Type = entity.Type,
                    IsActive = entity.IsActive
                };
            }
            catch
            {
                throw;
            }
        }

        public async Task<Guid> CreateAsync(ValueModel model)
        {
            try
            {
                var entity = new Value
                {
                    Type = model.Type,
                    IsActive = model.IsActive
                };
                return await _repository.AddAsync(entity);
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Guid id, ValueModel model)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null) return false;
                entity.Type = model.Type;
                entity.IsActive = model.IsActive;
                await _repository.UpdateAsync(entity);
                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null) return false;
                await _repository.DeleteAsync(entity);
                return true;
            }
            catch
            {
                throw;
            }
        }
    }
}
