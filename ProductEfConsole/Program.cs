using ProductConsoleEF.Models;

IProductService productService = new ProductService();
ICategoryService categoryService = new CategoryService();

while (true)
{
    Console.WriteLine("\n========== MENU ==========");
    Console.WriteLine("1. Thêm sản phẩm");
    Console.WriteLine("2. Xem danh sách");
    Console.WriteLine("3. Tìm sản phẩm theo ID");
    Console.WriteLine("4. Cập nhật sản phẩm");
    Console.WriteLine("5. Xóa sản phẩm");
    Console.WriteLine("6. Tìm kiếm theo từ khóa");
    Console.WriteLine("7. Phân trang sản phẩm");
    Console.WriteLine("8. Sắp xếp sản phẩm");
    Console.WriteLine("9. Tìm kiếm + Sắp xếp + Phân trang");
    Console.WriteLine("10. Xóa Category");
    Console.WriteLine("11. Thêm Category");
    Console.WriteLine("12. Xem danh sách Category");
    Console.WriteLine("13. Cập nhật Category");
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
                        Console.WriteLine(p.ToString());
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
                    Console.WriteLine(product.ToString());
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
        case 6:
            {
                Console.Write("Nhập từ khóa: ");
                string? keyword = Console.ReadLine();

                var products = productService.SearchByKeyWord(keyword!);

                foreach (var p in products)
                {
                    Console.WriteLine(p.ToString());
                }

                break;
            }
        case 7:
            {
                int page;
                int pageSize;

                Console.Write("Nhập số trang: ");
                while (!int.TryParse(Console.ReadLine(), out page))
                {
                    Console.Write("Số trang không hợp lệ. Nhập lại: ");
                }

                Console.Write("Nhập số lượng sản phẩm mỗi trang: ");
                while (!int.TryParse(Console.ReadLine(), out pageSize))
                {
                    Console.Write("Số lượng không hợp lệ. Nhập lại: ");
                }

                var products = productService.GetPagedProducts(page, pageSize);

                if (products.Count == 0)
                {
                    Console.WriteLine("Không có dữ liệu.");
                }
                else
                {
                    Console.WriteLine($"\n===== Trang {page} =====");

                    foreach (var product in products)
                    {
                        Console.WriteLine(product.ToString());
                    }
                }

                break;
            }
        case 8:
            {
                Console.WriteLine("1. Sắp xếp theo tên");
                Console.WriteLine("2. Sắp xếp theo giá");

                Console.Write("Chọn: ");

                if (!int.TryParse(Console.ReadLine(), out int sortChoice))
                {
                    Console.WriteLine("Lựa chọn không hợp lệ.");
                    break;
                }

                string sortBy;

                if (sortChoice == 1)
                {
                    sortBy = "name";
                }
                else if (sortChoice == 2)
                {
                    sortBy = "price";
                }
                else
                {
                    Console.WriteLine("Lựa chọn không hợp lệ.");
                    break;
                }

                var products = productService.SortProducts(sortBy);

                foreach (var product in products)
                {
                    Console.WriteLine(product);
                }

                break;
            }
        case 9:
            {
                Console.Write("Nhập từ khóa (Enter nếu không tìm): ");
                string? search = Console.ReadLine();

                Console.WriteLine("Sắp xếp:");
                Console.WriteLine("1. Theo tên");
                Console.WriteLine("2. Theo giá");
                Console.Write("Chọn: ");

                string? sortBy = null;

                if (int.TryParse(Console.ReadLine(), out int sortChoice))
                {
                    if (sortChoice == 1)
                    {
                        sortBy = "name";
                    }
                    else if (sortChoice == 2)
                    {
                        sortBy = "price";
                    }
                }

                int page;
                Console.Write("Nhập trang: ");
                while (!int.TryParse(Console.ReadLine(), out page))
                {
                    Console.Write("Trang không hợp lệ. Nhập lại: ");
                }

                int pageSize;
                Console.Write("Nhập số lượng mỗi trang: ");
                while (!int.TryParse(Console.ReadLine(), out pageSize))
                {
                    Console.Write("Số lượng không hợp lệ. Nhập lại: ");
                }

                var products = productService.GetPagedProducts(search, page, pageSize, sortBy);

                if (products.Count == 0)
                {
                    Console.WriteLine("Không có dữ liệu.");
                }
                else
                {
                    Console.WriteLine($"\n===== Trang {page} =====");

                    foreach (var product in products)
                    {
                        Console.WriteLine(product.ToString());
                    }
                }

                break;
            }
        case 10:
            {
                int id;

                Console.Write("Nhập ID Category cần xóa: ");

                while (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.Write("ID không hợp lệ. Nhập lại: ");
                }

                categoryService.DeleteCategory(id);

                break;
            }
        case 11:
            {
                Category category = new Category();

                Console.Write("Nhập tên Category: ");
                category.CategoryName = Console.ReadLine();

                categoryService.AddCategory(category);

                Console.WriteLine("Thêm Category thành công.");

                break;
            }
        case 12:
            {
                var categories = categoryService.GetAllCategories();

                if (categories.Count == 0)
                {
                    Console.WriteLine("Danh sách Category trống.");
                }
                else
                {
                    foreach (var category in categories)
                    {
                        Console.WriteLine($"{category.CategoryId} | {category.CategoryName}");
                    }
                }

                break;
            }
        case 13:
            {
                Category category = new Category();

                int id;

                Console.Write("Nhập ID Category: ");

                while (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.Write("ID không hợp lệ. Nhập lại: ");
                }

                category.CategoryId = id;

                Console.Write("Tên mới: ");
                category.CategoryName = Console.ReadLine();

                categoryService.UpdateCategory(category);

                Console.WriteLine("Cập nhật thành công.");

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