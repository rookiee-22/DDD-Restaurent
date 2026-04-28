using Application.Dtos.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.Products;

public interface IProductApplication
{
    public Task CreateProduct(CreateUpdateProductDto input);
    public Task UpdateProduct(int id, CreateUpdateProductDto input);
    public Task DeleteProduct(int id);
    public Task<ProductDto> GetProductbyId(int id);
    public Task<List<ProductDto>> GetAllProducts();
}
