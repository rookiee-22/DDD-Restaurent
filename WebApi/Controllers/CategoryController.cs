using Application.Applications.Categories;
using Application.Dtos.Category;
using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryApplication _categoryApplication;
        public CategoryController(ICategoryApplication categoryApplication)
        {
            _categoryApplication = categoryApplication;
        }
        [HttpPost]
        public async Task<ActionResult> AddCategory(CreateUpdateCategoryDto input)
        {
            try
            {
                await _categoryApplication.CreateCategory(input);
                return Ok("Category Created");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
          
            
        }
        [HttpGet]
        public async Task<List<CategoryDto>> GetCategory()
        {
            return await _categoryApplication.GetAllCategories();
        }
        [HttpGet("{id}")]

        public async Task<CategoryDto> GetCategory(int id)
        {
            return await _categoryApplication.GetCategoryById(id);


        }
        [HttpPut("{id}")]
        public async Task UpdateCategory(int id, CreateUpdateCategoryDto input)
        {
           //var category = await _categoryApplication.GetCategoryById(id);
           // if (category == null) {
           //     throw new Exception("Category not found");
           // }
            await _categoryApplication.UpdateCategory(id, input);
        }
        [HttpDelete("{id}")]
        public async Task DeleteCategory(int id)
        {
         
            await _categoryApplication.DeleteCategory(id);

        }

    }
}
