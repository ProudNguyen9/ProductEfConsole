namespace ProductConsoleEF.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string? ProductName { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public override string ToString()
        {
            return $"ID: {ProductId} | Tên: {ProductName} | Giá: {Price} | Số lượng: {Quantity} | Mô tả: {Description} | Ngày tạo: {CreatedAt:dd/MM/yyyy HH:mm:ss}";
        }
        public Category? Category { get; set; }
    }

}