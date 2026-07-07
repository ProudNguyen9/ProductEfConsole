using ProductConsoleEF.Models;

IProductService productService = new ProductService();

while (true)
{
    Console.WriteLine("\n========== MENU ==========");
    Console.WriteLine("1. Thêm sản phẩm");
    Console.WriteLine("2. Xem danh sách");
    Console.WriteLine("3. Tìm sản phẩm theo ID");
    Console.WriteLine("4. Cập nhật sản phẩm");
    Console.WriteLine("5. Xóa sản phẩm");
    Console.WriteLine("0. Thoát");

    Console.Write("Chọn: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Vui lòng nhập số!");
        continue;
    }

    switch (choice)
    {
        case 1:
        {
            Product product = new Product();

            Console.Write("Tên sản phẩm: ");
            product.ProductName = Console.ReadLine();

            decimal price;
            Console.Write("Giá: ");
            while (!decimal.TryParse(Console.ReadLine(), out price))
            {
                Console.Write("Giá không hợp lệ. Nhập lại: ");
            }
            product.Price = price;

            int quantity;
            Console.Write("Số lượng: ");
            while (!int.TryParse(Console.ReadLine(), out quantity))
            {
                Console.Write("Số lượng không hợp lệ. Nhập lại: ");
            }
            product.Quantity = quantity;

            Console.Write("Mô tả: ");
            product.Description = Console.ReadLine();

            productService.AddProduct(product);

            Console.WriteLine("Thêm sản phẩm thành công!");
            break;
        }

        case 2:
        {
            var products = productService.GetAllProducts();

            if (products.Count == 0)
            {
                Console.WriteLine("Danh sách sản phẩm trống.");
            }
            else
            {
                foreach (var p in products)
                {
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine($"ID        : {p.ProductId}");
                    Console.WriteLine($"Tên       : {p.ProductName}");
                    Console.WriteLine($"Giá       : {p.Price}");
                    Console.WriteLine($"Số lượng  : {p.Quantity}");
                    Console.WriteLine($"Mô tả     : {p.Description}");
                    Console.WriteLine($"Ngày tạo  : {p.CreatedAt}");
                }
            }

            break;
        }

        case 3:
        {
            int id;
            Console.Write("Nhập ID: ");

            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.Write("ID không hợp lệ. Nhập lại: ");
            }

            var product = productService.GetProductById(id);

            if (product == null)
            {
                Console.WriteLine("Không tìm thấy sản phẩm.");
            }
            else
            {
                Console.WriteLine("------------------------------------");
                Console.WriteLine($"ID        : {product.ProductId}");
                Console.WriteLine($"Tên       : {product.ProductName}");
                Console.WriteLine($"Giá       : {product.Price}");
                Console.WriteLine($"Số lượng  : {product.Quantity}");
                Console.WriteLine($"Mô tả     : {product.Description}");
                Console.WriteLine($"Ngày tạo  : {product.CreatedAt}");
            }

            break;
        }

        case 4:
        {
            Product product = new Product();

            int id;
            Console.Write("Nhập ID sản phẩm: ");

            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.Write("ID không hợp lệ. Nhập lại: ");
            }

            product.ProductId = id;

            Console.Write("Tên mới: ");
            product.ProductName = Console.ReadLine();

            decimal price;
            Console.Write("Giá mới: ");

            while (!decimal.TryParse(Console.ReadLine(), out price))
            {
                Console.Write("Giá không hợp lệ. Nhập lại: ");
            }

            product.Price = price;

            int quantity;
            Console.Write("Số lượng mới: ");

            while (!int.TryParse(Console.ReadLine(), out quantity))
            {
                Console.Write("Số lượng không hợp lệ. Nhập lại: ");
            }

            product.Quantity = quantity;

            Console.Write("Mô tả mới: ");
            product.Description = Console.ReadLine();

            productService.UpdateProduct(product);

            Console.WriteLine("Cập nhật thành công!");
            break;
        }

        case 5:
        {
            int id;

            Console.Write("Nhập ID cần xóa: ");

            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.Write("ID không hợp lệ. Nhập lại: ");
            }

            productService.DeleteProduct(id);
            Console.Write("Xóa thành công ");
            break;
        }

        case 0:
        {
            Console.WriteLine("Tạm biệt");
            return;
        }

        default:
        {
            Console.WriteLine("Lựa chọn không hợp lệ.");
            break;
        }
    }
}