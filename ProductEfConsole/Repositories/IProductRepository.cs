using ProductConsoleEF.Models;

public interface IProductRepository
{
    void Add(Product product);

    List<Product> GetAll();
    List<Product> GetByKeyWord(string keywork);

    Product? GetById(int id);

    void Update(Product product);

    void Delete(Product product);
    List<Product> GetPagedProducts(int page, int pageSize);
    List<Product> SortProducts(string sortBy);
    List<Product> GetPagedProducts(string? search, int page, int pageSize, string? sortBy);
}