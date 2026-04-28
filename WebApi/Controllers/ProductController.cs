using Application.Applications.Categories;
using Application.Applications.Products;
using Application.Dtos.Product;
using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductApplication _productApplication;
    public ProductController(IProductApplication productApplication,ICategoryApplication categoryApplication)
    {
        _productApplication = productApplication;
     
    }

    [HttpPost]
    public async Task<ActionResult> AddProduct(CreateUpdateProductDto input)
    {
        try
        {
            await _productApplication.CreateProduct(input);
            return Ok("Product Created");
        }
      catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpGet]
    public async Task<List<ProductDto>> GetProducts()
    {
       return await _productApplication.GetAllProducts();
        
    }
    
    [HttpGet("{id}")]
    public async Task<ProductDto> GetProductById(int id)
    {
        return await _productApplication.GetProductbyId(id);
       
    }
   
    [HttpPut("{id}")]
    public async Task UpdateProduct (int id,CreateUpdateProductDto input)
    {
        var product = await _productApplication.GetProductbyId(id);
        if(product == null) {
            NotFound();
        }
        await _productApplication.UpdateProduct(id, input);
    }
    [HttpDelete("{id}")]
    public async Task Delete(int id)
    {
        await _productApplication.DeleteProduct(id);

    }
}
