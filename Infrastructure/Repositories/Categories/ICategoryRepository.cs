using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.Categories;

public interface ICategoryRepository
{
    public Task CreateCategory(Category category);
    public Task<List<Category>> GetCategories();
    public Task DeleteCategory(Category category);
    public Task<Category> GetCategoryById(int id);
     public Task UpdateCategory(Category category);
    
}
