using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApiWithUnitTest.Data;
using WebApiWithUnitTest.Entities;
using WebApiWithUnitTest.Repositories;
using Xunit;

namespace WebApiWithUnitTest.Test
{
    public class ValuesRepositoryTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task AddAsync_AddsEntity()
        {
            var context = GetDbContext();
            var repo = new ValuesRepository(context);
            var value = new Value { Type = "Type1", IsActive = true };

            await repo.AddAsync(value);

            Assert.Single(context.Values);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsEntities()
        {
            var context = GetDbContext();
            context.Values.Add(new Value { Type = "Type2", IsActive = false });
            context.SaveChanges();

            var repo = new ValuesRepository(context);
            var result = await repo.GetAllAsync();

            Assert.Single(result);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsEntity_WhenExists()
        {
            var context = GetDbContext();
            var value = new Value { Type = "Type3", IsActive = true };
            context.Values.Add(value);
            context.SaveChanges();

            var repo = new ValuesRepository(context);
            var found = await repo.GetByIdAsync(value.Id);

            Assert.NotNull(found);
            Assert.Equal("Type3", found.Type);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesEntity()
        {
            var context = GetDbContext();
            var value = new Value { Type = "Type4", IsActive = false };
            context.Values.Add(value);
            context.SaveChanges();

            var repo = new ValuesRepository(context);
            value.Type = "Updated";
            await repo.UpdateAsync(value);

            var updated = await repo.GetByIdAsync(value.Id);
            Assert.Equal("Updated", updated.Type);
        }

        [Fact]
        public async Task DeleteAsync_RemovesEntity()
        {
            var context = GetDbContext();
            var value = new Value { Type = "Type5", IsActive = true };
            context.Values.Add(value);
            context.SaveChanges();

            var repo = new ValuesRepository(context);
            await repo.DeleteAsync(value);

            Assert.Empty(context.Values);
        }
    }
}