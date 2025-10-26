using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebApiWithUnitTest.Controllers;
using WebApiWithUnitTest.Models;
using WebApiWithUnitTest.Services;
using Xunit;

namespace WebApiWithUnitTest.Test
{
    public class ValuesControllerTests
    {
        private readonly Mock<IValuesService> _serviceMock;
        private readonly ValuesController _controller;

        public ValuesControllerTests()
        {
            _serviceMock = new Mock<IValuesService>();
            _controller = new ValuesController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkResult_WithoutValues()
        {
            // Arrange
            _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<ValueModel>());

            // Act
            var result = await _controller.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var values = Assert.IsAssignableFrom<IEnumerable<ValueModel>>(okResult.Value);
            Assert.Empty(values);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        public async Task GetAll_ReturnsOkResult_WithVariousCounts(int count)
        {
            // Arrange
            var list = new List<ValueModel>();
            for (int i = 0; i < count; i++)
                list.Add(new ValueModel { Type = $"Type{i}", IsActive = true });
            _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(list);

            // Act
            var result = await _controller.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var values = Assert.IsAssignableFrom<IEnumerable<ValueModel>>(okResult.Value);
            Assert.Equal(count, values.Count());
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenNull()
        {
            _serviceMock.Setup(s => s.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((ValueModel)null);

            var result = await _controller.Get(Guid.NewGuid());

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Theory]
        [InlineData("d290f1ee-6c54-4b01-90e6-d701748f0851", "TypeA", true)]
        [InlineData("e13b5c2a-2c2b-4c1a-8c2b-2c2b4c1a8c2b", "TypeB", false)]
        public async Task GetById_ReturnsValue(string guidStr, string type, bool isActive)
        {
            // Arrange
            var id = Guid.Parse(guidStr);
            var expectedModel = new ValueModel { Id = id, Type = type, IsActive = isActive };
            _serviceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(expectedModel);

            // Act
            var result = await _controller.Get(id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<ValueModel>(okResult.Value);
            Assert.Equal(id, value.Id);
            Assert.Equal(type, value.Type);
            Assert.Equal(isActive, value.IsActive);
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction()
        {
            var model = new ValueModel { Id = Guid.NewGuid(), Type = "Type2", IsActive = true };
            _serviceMock.Setup(s => s.CreateAsync(model)).Returns(Task.FromResult(Guid.NewGuid()));

            var result = await _controller.Post(model);

            Assert.IsType<CreatedAtActionResult>(result);
        }

        [Fact]
        public async Task Update_ReturnsNoContent_WhenSuccess()
        {
            _serviceMock.Setup(s => s.UpdateAsync(It.IsAny<Guid>(), It.IsAny<ValueModel>())).ReturnsAsync(true);

            var result = await _controller.Put(Guid.NewGuid(), new ValueModel { Type = "Type3", IsActive = false });

            Assert.IsType<NoContentResult>(result);
        }

        [Theory]
        [InlineData("d290f1ee-6c54-4b01-90e6-d701748f0851", "TypeA", true)]
        [InlineData("e13b5c2a-2c2b-4c1a-8c2b-2c2b4c1a8c2b", "TypeB", false)]
        public async Task Update_ReturnsSuccessResponse(string guidStr, string type, bool isActive)
        {
            // Arrange
            var id = Guid.Parse(guidStr);
            var model = new ValueModel { Id = id, Type = type, IsActive = isActive };
            _serviceMock.Setup(s => s.UpdateAsync(id, model)).ReturnsAsync(true);

            // Act
            var result = await _controller.Put(id, model);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenSuccess()
        {
            _serviceMock.Setup(s => s.DeleteAsync(It.IsAny<Guid>())).ReturnsAsync(true);

            var result = await _controller.Delete(Guid.NewGuid());

            Assert.IsType<NoContentResult>(result);
        }
    }
}