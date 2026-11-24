using MyStore_2026_10_12.Contracts;

namespace MyStore_2026_10_12.Services;

public interface IProductService
{
    IReadOnlyList<ProductResponse> GetAll();
    ProductResponse? GetById(int id);
    ProductResponse Create(CreateProductRequest request);
    ProductResponse? Update(int id, UpdateProductRequest request);
    bool Delete(int id);
}
