using Microsoft.EntityFrameworkCore;
using ProductConsoleEF.Data;
using ProductConsoleEF.Models;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository()
    {
        _context = new AppDbContext();
    }

    public void Add(Product product)
    {
        _context.Products.Add(product);
        _context.SaveChanges();
    }

    public List<Product> GetAll()
    {
        return  _context.Products
                   .Include(p => p.Category)
                   .ToList();
    }

    public Product? GetById(int id)
    {
        return _context.Products.Find(id);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
        _context.SaveChanges();
    }

    public void Delete(Product product)
    {
        _context.Products.Remove(product);
        _context.SaveChanges();
    }

    public List<Product> GetByKeyWord(string keyword)
    {
        return _context.Products.Where(p => p.ProductName!.ToLower().Contains(keyword))
        .ToList();
    }
    public List<Product> GetPagedProducts(int page, int pageSize)
    {
        return _context.Products
                       .Skip((page - 1) * pageSize)
                       .Take(pageSize)
                       .ToList();
    }
    public List<Product> SortProducts(string sortBy)
    {
        if (sortBy == "name")
        {
            return _context.Products
                           .OrderBy(p => p.ProductName)
                           .ToList();
        }

        if (sortBy == "price")
        {
            return _context.Products
                           .OrderBy(p => p.Price)
                           .ToList();
        }

        return new List<Product>();
    }
    public List<Product> GetPagedProducts(string? search ,int page,int pageSize,string? sortBy)
{
    IQueryable<Product> query = _context.Products;

    // Search
    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(p => p.ProductName!.Contains(search));
    }

    // Sort
    if (sortBy == "name")
    {
        query = query.OrderBy(p => p.ProductName);
    }
    else if (sortBy == "price")
    {
        query = query.OrderBy(p => p.Price);
    }

    // Paging
    query = query.Skip((page - 1) * pageSize)
                 .Take(pageSize);

    return query.ToList();
}
}