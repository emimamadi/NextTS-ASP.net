using System.ComponentModel.DataAnnotations;

namespace MyStore_2026_10_12.Contracts;

/// <summary>Payload for creating a product in the store catalog.</summary>
public sealed record CreateProductRequest
{
    /// <summary>Product display name.</summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string Name { get; init; }

    /// <summary>Product category.</summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string Category { get; init; }

    /// <summary>Unit price of the product.</summary>
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public required decimal Price { get; init; }

    /// <summary>Available quantity in stock.</summary>
    [Range(0, int.MaxValue)]
    public required int Stock { get; init; }
}

/// <summary>Payload for replacing a product in the store catalog.</summary>
public sealed record UpdateProductRequest
{
    /// <summary>Product display name.</summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string Name { get; init; }

    /// <summary>Product category.</summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string Category { get; init; }

    /// <summary>Unit price of the product.</summary>
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public required decimal Price { get; init; }

    /// <summary>Available quantity in stock.</summary>
    [Range(0, int.MaxValue)]
    public required int Stock { get; init; }
}

/// <summary>Product details returned by the store catalog API.</summary>
public sealed record ProductResponse(
    int Id,
    string Name,
    string Category,
    decimal Price,
    int Stock);
