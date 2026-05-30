using Microsoft.AspNetCore.Mvc.RazorPages;
using LaptopEcommerceAndMore.Data;
using Microsoft.EntityFrameworkCore;

namespace LaptopEcommerceAndMore.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- Các thuộc tính cũ định danh tường minh ---
        public decimal TotalRevenue { get; set; }
        public int LaptopsInStock { get; set; }
        public int PendingOrders { get; set; }

        // Chỉ định rõ ràng Type từ Models để không bị trùng với Namespace thư mục con
        public IList<LaptopEcommerceAndMore.Models.Orders> RecentOrders { get; set; } = new List<LaptopEcommerceAndMore.Models.Orders>();

        // --- DỮ LIỆU ĐƯỢC THÊM MỚI ---
        public int TotalUsers { get; set; }
        public List<BestSellerViewModel> BestSellers { get; set; } = new List<BestSellerViewModel>();
        public List<LaptopEcommerceAndMore.Models.Products> LowStockProducts { get; set; } = new List<LaptopEcommerceAndMore.Models.Products>();

        public async Task OnGetAsync()
        {
            // 1. Tính tổng doanh thu từ các đơn hàng đã thanh toán
            TotalRevenue = await _context.Orders
                .Where(o => o.Status == "Paid" || o.Status == "Success")
                .SumAsync(o => o.TotalAmount);

            // 2. Tính tổng số lượng laptop tồn kho
            LaptopsInStock = await _context.Products
                .SumAsync(p => p.StockQuantity);

            // 3. Đếm số đơn hàng đang chờ xử lý
            PendingOrders = await _context.Orders
                .CountAsync(o => o.Status == "Pending");

            // 4. Đếm tổng số khách hàng
            TotalUsers = await _context.Users
                .CountAsync(u => u.Role == "Customer" || u.Role == null);

            // 5. Lấy danh sách 5 đơn hàng mới nhất
            RecentOrders = await _context.Orders
                .Include(o => o.User) // Đảm bảo nạp thông tin User tránh lỗi Null trên giao diện
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            // 6. Thống kê top 4 Laptop bán chạy nhất
            BestSellers = await _context.OrderDetails
                .GroupBy(od => new { od.ProductID, od.Product.ProductName, od.Product.ProductImage })
                .Select(g => new BestSellerViewModel
                {
                    ProductID = g.Key.ProductID,
                    ProductName = g.Key.ProductName,
                    ProductImage = g.Key.ProductImage,
                    TotalSold = g.Sum(od => od.Quantity)
                })
                .OrderByDescending(b => b.TotalSold)
                .Take(4)
                .ToListAsync();

            // 7. Lấy danh sách sản phẩm sắp hết hàng (Định danh rõ Models.Products)
            LowStockProducts = await _context.Products
                .Include(p => p.Brand)
                .Where(p => p.StockQuantity <= 5)
                .OrderBy(p => p.StockQuantity)
                .Take(5)
                .ToListAsync();
        }
    }

    // Class phụ hỗ trợ đóng gói dữ liệu Top bán chạy
    public class BestSellerViewModel
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public int TotalSold { get; set; }
    }
}