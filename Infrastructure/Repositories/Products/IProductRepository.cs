

using Domain;

namespace Infrastructure.Repositories.Products;

public interface IProductRepository
{
    public Task CreateProduct(Product product);
    public Task UpdateProduct(Product product);
    public Task DeleteProduct(Product product);
    public Task<Product> GetProductById(int id);
    public Task<List<Product>> GetProducts();
}

