using ProductConsoleEF.Data;
using ProductConsoleEF.Models;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context = new AppDbContext();

    public List<Category> GetAll()
    {
        return _context.Category.ToList();
    }

    public Category? GetById(int id)
    {
        return _context.Category.Find(id);
    }

    public void Add(Category category)
    {
        _context.Category.Add(category);
        _context.SaveChanges();
    }

    public void Update(Category category)
    {
        _context.Category.Update(category);
        _context.SaveChanges();
    }

    public void Delete(Category category)
    {
        _context.Category.Remove(category);
        _context.SaveChanges();
    }

    public bool HasProducts(int categoryId)
    {
        return _context.Products.Any(p => p.CategoryId == categoryId);
    }
}