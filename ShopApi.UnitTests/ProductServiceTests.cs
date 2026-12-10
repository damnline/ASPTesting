using System;
using Moq;
using ShopApi.Models;
using ShopApi.Repositories;
using ShopApi.Services;

namespace ShopApi.UnitTests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repoMock;
    private readonly ProductService _service;

    /*
    Створюєте тест-кейс, з параметрами, перевірити що при пустій назві чи нульовій ціні викидається ArgumentException
    
    */
    public ProductServiceTests()
    {
        _repoMock = new Mock<IProductRepository>();
        _service = new ProductService(_repoMock.Object);
    }
    [Theory]
    [InlineData(100, 5, 500)]
    [InlineData(100, 10, 900)]
    [InlineData(100, 50, 4000)]
    public void CalculateBulkPrice_AppliesCorrectDiscount_BasedOnQuantity(decimal price, int quantity, decimal expectedTotal)
    {
        var result = _service.CalculateBulkPrice(price, quantity);

        Assert.Equal(expectedTotal, result);
    }

    [Fact]
    public async Task CreateAsync_CreatesAndReturnsProduct_WhenDataIsValid()
    {
        var dto= new CreateProductDto{Name = " Laptop 14\" ", Price = 1200m, Stock=4};

        // перехоплюємо поведінку, щоб не викликались реальні методи, задаємо просто що вони мають повернути
        _repoMock.Setup(r=>r.ExistsByNameAsync(dto.Name)).ReturnsAsync(false);
        _repoMock.Setup(r=>r.AddAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product p)=>{p.Id = 99; return p;});

        var result = await _service.CreateAsync(dto);

        Assert.Equal(99, result.Id);
        Assert.Equal("Laptop 14\"", result.Name);
        _repoMock.Verify(r=>r.AddAsync(It.IsAny<Product>()),Times.Once);
    }
    [Fact]
    public async Task CreateAsync_ThrowsInvalidOperationExcpetion_WhenProductNameExist()
    {
        var dto= new CreateProductDto{Name = " Laptop 14\" ", Price = 1200m, Stock=4};
        _repoMock.Setup(r=>r.ExistsByNameAsync(dto.Name)).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(()=> _service.CreateAsync(dto));

        _repoMock.Verify(r=>r.AddAsync(It.IsAny<Product>()), Times.Never);
    }
}
