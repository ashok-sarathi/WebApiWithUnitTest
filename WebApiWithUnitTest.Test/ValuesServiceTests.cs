using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using WebApiWithUnitTest.Entities;
using WebApiWithUnitTest.Models;
using WebApiWithUnitTest.Repositories;
using WebApiWithUnitTest.Services;
using Xunit;

namespace WebApiWithUnitTest.Test
{
    public class ValuesServiceTests
    {
        private readonly Mock<IValuesRepository> _repoMock;
        private readonly ValuesService _service;

        public ValuesServiceTests()
        {
            _repoMock = new Mock<IValuesRepository>();
            _service = new ValuesService(_repoMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsValueModels()
        {
            // Arrange
            var entities = new List<Value>
        {
            new Value { Id = Guid.NewGuid(), Type = "Type1", IsActive = true }
        };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(entities);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Single(result);
            Assert.Equal("Type1", result.First().Type);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsValueModel_WhenFound()
        {
            var id = Guid.NewGuid();
            var entity = new Value { Id = id, Type = "Type2", IsActive = false };
            _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(entity);

            var result = await _service.GetByIdAsync(id);

            Assert.NotNull(result);
            Assert.Equal("Type2", result.Type);
        }

        [Fact]
        public async Task CreateAsync_CallsRepositoryAdd()
        {
            var model = new ValueModel { Type = "Type3", IsActive = true };
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Value>())).Returns(Task.FromResult(Guid.NewGuid()));

            await _service.CreateAsync(model);

            _repoMock.Verify(r => r.AddAsync(It.Is<Value>(v => v.Type == "Type3" && v.IsActive)), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsFalse_WhenNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Value)null);

            var result = await _service.UpdateAsync(Guid.NewGuid(), new ValueModel { Type = "Type4", IsActive = false });

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Value)null);

            var result = await _service.DeleteAsync(Guid.NewGuid());

            Assert.False(result);
        }
    }
}