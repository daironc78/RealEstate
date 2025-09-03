using Moq;
using RealEstate.Application.DTOs;
using RealEstate.Application.Services;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Interfaces;

namespace RealEstate.UnitTest
{
    [TestFixture]
    public class PropertyServiceTests
    {
        private Mock<IPropertyRepository> _propertyRepositoryMock;
        private PropertyService _service;

        [SetUp]
        public void Setup()
        {
            _propertyRepositoryMock = new Mock<IPropertyRepository>();
            _service = new PropertyService(_propertyRepositoryMock.Object);
        }

        [Test]
        public async Task CreatePropertyAsync_ReturnsId()
        {
            var dto = new CreatePropertyDto { Name = "Test", Address = "Test St", Price = 100000, IdOwner = 1 };
            _propertyRepositoryMock.Setup(r => r.GetOwnerByIdAsync(1)).ReturnsAsync(new Owner { IdOwner = 1 });
            _propertyRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Property>()))
                .Callback<Property>(p => p.IdProperty = 10)
                .Returns(Task.CompletedTask);

            var result = await _service.CreatePropertyAsync(dto);

            Assert.AreEqual(10, result);
        }

        [Test]
        public void CreatePropertyAsync_ThrowsException_WhenOwnerNotFound()
        {
            var dto = new CreatePropertyDto { Name = "Test", Address = "Test St", Price = 100000, IdOwner = 99 };
            _propertyRepositoryMock.Setup(r => r.GetOwnerByIdAsync(99)).ReturnsAsync((Owner)null);

            Assert.ThrowsAsync<ArgumentException>(async () => await _service.CreatePropertyAsync(dto));
        }

        [Test]
        public async Task AddImageAsync_ReturnsTrue_WhenPropertyExists()
        {
            _propertyRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Property { IdProperty = 1 });
            _propertyRepositoryMock.Setup(r => r.AddImageAsync(1, It.IsAny<PropertyImage>())).Returns(Task.CompletedTask);

            var imageBytes = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/wIAAgMBApUAAAAASUVORK5CYII=");
            var result = await _service.AddImageAsync(1, new AddImageDto { File = imageBytes, Enabled = true });

            Assert.IsTrue(result);
        }

        [Test]
        public async Task AddImageAsync_ReturnsFalse_WhenPropertyNotFound()
        {
            _propertyRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Property)null);

            var imageBytes = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/wIAAgMBApUAAAAASUVORK5CYII=");
            var result = await _service.AddImageAsync(1, new AddImageDto { File = imageBytes, Enabled = true });

            Assert.IsFalse(result);
        }

        [Test]
        public async Task ChangePriceAsync_ReturnsTrue_WhenPropertyExists()
        {
            _propertyRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Property { IdProperty = 1 });
            _propertyRepositoryMock.Setup(r => r.ChangePriceAsync(1, 200000)).Returns(Task.CompletedTask);

            var result = await _service.ChangePriceAsync(1, new ChangePriceDto { NewPrice = 200000 });

            Assert.IsTrue(result);
        }

        [Test]
        public async Task ChangePriceAsync_ReturnsFalse_WhenPropertyNotFound()
        {
            _propertyRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Property)null);

            var result = await _service.ChangePriceAsync(1, new ChangePriceDto { NewPrice = 200000 });

            Assert.IsFalse(result);
        }

        [Test]
        public async Task UpdatePropertyAsync_ReturnsTrue_WhenPropertyExists()
        {
            _propertyRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Property { IdProperty = 1 });
            _propertyRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Property>())).Returns(Task.CompletedTask);

            var dto = new CreatePropertyDto { Name = "Test", Address = "Test St", Price = 100000, IdOwner = 1 };
            var result = await _service.UpdatePropertyAsync(1, dto);

            Assert.IsTrue(result);
        }

        [Test]
        public async Task UpdatePropertyAsync_ReturnsFalse_WhenPropertyNotFound()
        {
            _propertyRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Property)null);

            var dto = new CreatePropertyDto { Name = "Test", Address = "Test St", Price = 100000, IdOwner = 1 };
            var result = await _service.UpdatePropertyAsync(1, dto);

            Assert.IsFalse(result);
        }

        [Test]
        public async Task GetPropertyByIdAsync_ReturnsPropertyDto()
        {
            var property = new Property { IdProperty = 1, Name = "Test", Address = "Test St", Price = 100000, IdOwner = 1 };
            _propertyRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(property);

            var result = await _service.GetPropertyByIdAsync(1);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.IdProperty);
        }

        [Test]
        public async Task ListPropertiesAsync_ReturnsList()
        {
            var properties = new List<Property> { new Property { IdProperty = 1, Name = "Test", Address = "Test St", Price = 100000, IdOwner = 1 } };
            _propertyRepositoryMock.Setup(r => r.GetFilteredAsync(It.IsAny<RealEstate.Domain.Filters.PropertyFilter>())).ReturnsAsync(properties);

            var result = await _service.ListPropertiesAsync(null);

            Assert.IsNotNull(result);
            Assert.IsNotEmpty(result);
        }
    }
}