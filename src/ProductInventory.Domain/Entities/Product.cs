namespace ProductInventory.Domain.Entities;

/// <summary>
/// Represents a product in the inventory.
/// </summary>
public sealed class Product
{
    public const int MaxProductNameLength = 200;

    private Product()
    {
    }

    private Product(Guid idProduct, string productName, int productAmount, decimal productPrice)
    {
        IdProduct = idProduct;
        ProductName = productName;
        ProductAmount = productAmount;
        ProductPrice = productPrice;
    }

    public Guid IdProduct { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int ProductAmount { get; private set; }
    public decimal ProductPrice { get; private set; }

    /// <summary>
    /// Validates product field invariants and returns an error message if invalid, or null when valid.
    /// </summary>
    public static string? Validate(string? productName, int productAmount, decimal productPrice)
    {
        if (string.IsNullOrWhiteSpace(productName))
        {
            return "ProductName is required and cannot be empty or whitespace.";
        }

        if (productName.Trim().Length > MaxProductNameLength)
        {
            return $"ProductName cannot exceed {MaxProductNameLength} characters.";
        }

        if (productAmount < 0)
        {
            return "ProductAmount cannot be negative.";
        }

        if (productPrice < 0)
        {
            return "ProductPrice cannot be negative.";
        }

        return null;
    }

    /// <summary>
    /// Creates a new <see cref="Product"/> after enforcing domain invariants.
    /// </summary>
    public static Product Create(string productName, int productAmount, decimal productPrice, Guid? idProduct = null)
    {
        var validationError = Validate(productName, productAmount, productPrice);
        if (validationError is not null)
        {
            throw new ArgumentException(validationError);
        }

        var resolvedId = idProduct is { } id && id != Guid.Empty ? id : Guid.NewGuid();
        return new Product(resolvedId, productName.Trim(), productAmount, productPrice);
    }

    /// <summary>
    /// Updates the product properties after enforcing domain invariants.
    /// </summary>
    public void Update(string productName, int productAmount, decimal productPrice)
    {
        var validationError = Validate(productName, productAmount, productPrice);
        if (validationError is not null)
        {
            throw new ArgumentException(validationError);
        }

        ProductName = productName.Trim();
        ProductAmount = productAmount;
        ProductPrice = productPrice;
    }
}
