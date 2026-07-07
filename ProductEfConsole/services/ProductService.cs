using ProductConsoleEF.Models;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly ProductValidator validator = new ProductValidator();
    public ProductService()
    {
        _repository = new ProductRepository();
    }

    public void AddProduct(Product product)
    {
        List<string> validationErrors = validator.Validate(product);
        if (validationErrors.Count() == 0)
        {
            _repository.Add(product);
        }
        else
        {
            foreach (var i in validationErrors)
            {
                Console.WriteLine("Lỗi :" + i);
            }
        }
    }

    public List<Product> GetAllProducts()
    {
        return _repository.GetAll();
    }

    public Product? GetProductById(int id)
    {
        return _repository.GetById(id);
    }

    public void UpdateProduct(Product product)
    {
        var oldProduct = _repository.GetById(product.ProductId);

        if (oldProduct == null)
        {
            Console.WriteLine("Không tìm thấy sản phẩm.");
            return;
        }

        oldProduct.ProductName = product.ProductName;
        oldProduct.Price = product.Price;

        _repository.Update(oldProduct);
    }

    public void DeleteProduct(int id)
    {
        var product = _repository.GetById(id);

        if (product == null)
        {
            Console.WriteLine("Không tìm thấy sản phẩm.");
            return;
        }

        _repository.Delete(product);
    }

    public List<Product> SearchByKeyWord(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            Console.WriteLine("Keyword không hợp lệ.");
            return new List<Product>();
        }

        var products = _repository.GetByKeyWord(keyword);

        if (products.Count == 0)
        {
            Console.WriteLine("Không tìm thấy sản phẩm.");
        }

        return products;
    }


}