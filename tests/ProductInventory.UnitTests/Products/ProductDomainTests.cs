using ProductInventory.Domain.Entities;

namespace ProductInventory.UnitTests.Products;

public sealed class ProductDomainTests
{
    [Fact]
    public void Create_WithValidData_TrimsNameAndAssignsGuid()
    {
        var product = Product.Create("  Mechanical Keyboard  ", 15, 129.99m);

        Assert.NotEqual(Guid.Empty, product.IdProduct);
        Assert.Equal("Mechanical Keyboard", product.ProductName);
        Assert.Equal(15, product.ProductAmount);
        Assert.Equal(129.99m, product.ProductPrice);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyOrWhitespaceName_ThrowsArgumentException(string invalidName)
    {
        Assert.Throws<ArgumentException>(() => Product.Create(invalidName, 1, 10m));
    }

    [Fact]
    public void Create_WithNameExceedingMaxLength_ThrowsArgumentException()
    {
        var tooLongName = new string('A', Product.MaxProductNameLength + 1);

        Assert.Throws<ArgumentException>(() => Product.Create(tooLongName, 1, 10m));
    }

    [Fact]
    public void Create_WithNegativeAmount_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Product.Create("Mouse", -1, 19.99m));
    }

    [Fact]
    public void Create_WithNegativePrice_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Product.Create("Mouse", 5, -0.01m));
    }

    [Fact]
    public void Update_WithValidData_MutatesPropertiesAndKeepsId()
    {
        var id = Guid.NewGuid();
        var product = Product.Create("Mouse", 5, 19.99m, id);

        product.Update("  Gaming Mouse  ", 12, 49.50m);

        Assert.Equal(id, product.IdProduct);
        Assert.Equal("Gaming Mouse", product.ProductName);
        Assert.Equal(12, product.ProductAmount);
        Assert.Equal(49.50m, product.ProductPrice);
    }
}
