using MyStore_2026_10_12.Contracts;

namespace MyStore_2026_10_12.Services;

public sealed class ProductService : IProductService
{
    private readonly object _sync = new();
    private readonly List<Product> _products =
    [
        new() { Id = 1, Name = "Classic Tee", Category = "Apparel", Price = 29.99m, Stock = 18 },
        new() { Id = 2, Name = "Water Bottle", Category = "Lifestyle", Price = 14.50m, Stock = 27 },
        new() { Id = 3, Name = "Headphones", Category = "Electronics", Price = 89.90m, Stock = 10 },
        new() { Id = 4, Name = "Running Shoes", Category = "Sports", Price = 119.99m, Stock = 12 }
    ];

    public IReadOnlyList<ProductResponse> GetAll()
    {
        lock (_sync)
        {
            return _products.Select(ToResponse).ToArray();
        }
    }

    public ProductResponse? GetById(int id)
    {
        lock (_sync)
        {
            var product = _products.FirstOrDefault(item => item.Id == id);
            return product is null ? null : ToResponse(product);
        }
    }

    public ProductResponse Create(CreateProductRequest request)
    {
        lock (_sync)
        {
            ValidateRequest(request.Name, request.Category, request.Price, request.Stock);

            var product = new Product
            {
                Id = _products.Count == 0 ? 1 : _products.Max(item => item.Id) + 1,
                Name = request.Name.Trim(),
                Category = request.Category.Trim(),
                Price = request.Price,
                Stock = request.Stock
            };

            _products.Add(product);
            return ToResponse(product);
        }
    }

    public ProductResponse? Update(int id, UpdateProductRequest request)
    {
        lock (_sync)
        {
            var product = _products.FirstOrDefault(item => item.Id == id);
            if (product is null)
                return null;

            ValidateRequest(request.Name, request.Category, request.Price, request.Stock);

            product.Name = request.Name.Trim();
            product.Category = request.Category.Trim();
            product.Price = request.Price;
            product.Stock = request.Stock;
            return ToResponse(product);
        }
    }

    public bool Delete(int id)
    {
        lock (_sync)
        {
            var product = _products.FirstOrDefault(item => item.Id == id);
            return product is not null && _products.Remove(product);
        }
    }

    private static ProductResponse ToResponse(Product product) =>
        new(product.Id, product.Name, product.Category, product.Price, product.Stock);

    private static void ValidateRequest(
        string name,
        string category,
        decimal price,
        int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.", nameof(name));

        if (name.Length > 100)
            throw new ArgumentException("Product name must be 100 characters or fewer.", nameof(name));

        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Product category is required.", nameof(category));

        if (category.Length > 100)
            throw new ArgumentException("Product category must be 100 characters or fewer.", nameof(category));

        if (price < 0)
            throw new ArgumentException("Product price cannot be negative.", nameof(price));

        if (stock < 0)
            throw new ArgumentException("Product stock cannot be negative.", nameof(stock));
    }

    private sealed class Product
    {
        public int Id { get; init; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
