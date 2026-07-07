using ProductConsoleEF.Models;

public interface IProductRepository
{
    void Add(Product product);

    List<Product> GetAll();

    Product? GetById(int id);

    void Update(Product product);

    void Delete(Product product);
}