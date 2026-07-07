using ProductConsoleEF.Models;

public interface ICategoryRepository
{
    List<Category> GetAll();

    Category? GetById(int id);

    void Add(Category category);

    void Update(Category category);

    void Delete(Category category);

    bool HasProducts(int categoryId);
}