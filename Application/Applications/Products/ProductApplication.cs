using Application.Dtos.Product;
using AutoMapper;
using Domain;
using Infrastructure.Repositories.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.Products;

public class ProductApplication : IProductApplication
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public ProductApplication(IProductRepository productRepository,IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task CreateProduct(CreateUpdateProductDto input)
    {
       var product = _mapper.Map<Product>(input);
        await  _productRepository.CreateProduct(product);
    }

    public async Task DeleteProduct(int id)
    {
        var category = await _productRepository.GetProductById(id);
        if (category == null)
            throw new Exception("Product not found");
        await _productRepository.DeleteProduct(category);
    }

    public async Task<List<ProductDto>> GetAllProducts()
    {
        var categories = await _productRepository.GetProducts();
        return _mapper.Map<List<ProductDto>>(categories);
    }

    public async Task<ProductDto> GetProductbyId(int id)
    {
        var product = await _productRepository.GetProductById(id);
        if(product == null)
        {
            throw new Exception("Product not found");
        }
        return _mapper.Map<ProductDto>(product);
    }

    public async Task UpdateProduct(int id, CreateUpdateProductDto input)
    {
        var product = await _productRepository.GetProductById(id);
        if(product == null)
            throw new Exception("Product not found");
        _mapper.Map(input, product);
        await _productRepository.UpdateProduct(product);
    }
}
