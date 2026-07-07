using ProductConsoleEF.Models;

public interface ICategoryService
{
    List<Category> GetAllCategories();

    Category? GetCategoryById(int id);

    void AddCategory(Category category);

    void UpdateCategory(Category category);

    void DeleteCategory(int id);
}