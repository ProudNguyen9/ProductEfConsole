using ProductConsoleEF.Models;

public interface IProductService
{
    void AddProduct(Product product);

    List<Product> GetAllProducts();
    List<Product> SearchByKeyWord(string keywork);

    Product? GetProductById(int id);

    void UpdateProduct(Product product);

    void DeleteProduct(int id);
    List<Product> GetPagedProducts(int page, int pageSize);
    List<Product> SortProducts(string sortBy);
    List<Product> GetPagedProducts(string? search, int page, int pageSize, string? sortBy);

}