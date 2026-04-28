using Application.Dtos.Category;
using AutoMapper;
using Domain;
using Infrastructure.Repositories.Categories;
using System.Threading.Tasks;

namespace Application.Applications.Categories;

public class CategoryApplication : ICategoryApplication
{
    private readonly ICategoryRepository _categoryRepository;
   private readonly IMapper _mapper;
    public CategoryApplication(ICategoryRepository  categoryRepository,IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task CreateCategory(CreateUpdateCategoryDto input)
    {
        var category= _mapper.Map<Category>(input);
        await _categoryRepository.CreateCategory(category);
    }

    public async Task DeleteCategory(int id)
    {
        var category = await _categoryRepository.GetCategoryById(id);
        if (category == null)
            throw new Exception("Category not found");
        await _categoryRepository.DeleteCategory(category);
    }

    public async Task<List<CategoryDto>> GetAllCategories()
    {
        var categories = await _categoryRepository.GetCategories();
        return _mapper.Map<List<CategoryDto>>(categories);
    }

    public async Task<CategoryDto> GetCategoryById(int id)
    {
       var category=await _categoryRepository.GetCategoryById(id);
        if (category == null)
            throw new Exception("Category not found");
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task UpdateCategory(int id, CreateUpdateCategoryDto input)
    {
        var category = await _categoryRepository.GetCategoryById(id);
        if (category == null)
            throw new Exception("Category not found");
        _mapper.Map(input, category);
        await _categoryRepository.UpdateCategory(category);
    }
}
