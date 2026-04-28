using Application.Dtos.Category;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.Categories;

public interface ICategoryApplication
{
    public Task CreateCategory(CreateUpdateCategoryDto input);
    public Task UpdateCategory(int id, CreateUpdateCategoryDto input);
    public Task<CategoryDto> GetCategoryById(int id);
    public Task DeleteCategory(int id);
    public Task<List<CategoryDto>> GetAllCategories();
}
