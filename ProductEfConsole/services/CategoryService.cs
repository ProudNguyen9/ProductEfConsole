using ProductConsoleEF.Models;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService()
    {
        _repository = new CategoryRepository();
    }

    public List<Category> GetAllCategories()
    {
        return _repository.GetAll();
    }

    public Category? GetCategoryById(int id)
    {
        return _repository.GetById(id);
    }

    public void AddCategory(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.CategoryName))
        {
            Console.WriteLine("Tên loại sản phẩm không được để trống.");
            return;
        }

        _repository.Add(category);
    }

    public void UpdateCategory(Category category)
    {
        var oldCategory = _repository.GetById(category.CategoryId);

        if (oldCategory == null)
        {
            Console.WriteLine("Không tìm thấy loại sản phẩm.");
            return;
        }

        oldCategory.CategoryName = category.CategoryName;

        _repository.Update(oldCategory);
    }

    public void DeleteCategory(int id)
    {
        var category = _repository.GetById(id);

        if (category == null)
        {
            Console.WriteLine("Không tìm thấy loại sản phẩm.");
            return;
        }

        if (_repository.HasProducts(id))
        {
            Console.WriteLine("Không thể xóa. Loại sản phẩm vẫn còn sản phẩm.");
            return;
        }

        _repository.Delete(category);

        Console.WriteLine("Xóa thành công.");
    }
}