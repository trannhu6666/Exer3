using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SaleManagementCore.Models; 
using System.Text.Json;

namespace SaleManagementCore.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly SaleManagementContext _context;

        public CreateModel(SaleManagementContext context)
        {
            _context = context;
        }

        // Dùng để đổ dữ liệu ra Dropdown list
        public SelectList AgentList { get; set; } = default!;
        public SelectList ItemList { get; set; } = default!;


        // Nhận ID Đại lý được chọn
        [BindProperty]
        public int SelectedAgentId { get; set; }

        // Nhận chuỗi JSON chứa danh sách sản phẩm từ JavaScript truyền lên
        [BindProperty]
        public string OrderDetailsJson { get; set; } = default!;

        public void OnGet()
        {
            // Load dữ liệu lên Dropdown khi mở trang
            AgentList = new SelectList(_context.Agents, "AgentId", "AgentName");
            ItemList = new SelectList(_context.Items, "ItemId", "ItemName");
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(OrderDetailsJson) || OrderDetailsJson == "[]")
            {
                ModelState.AddModelError("", "Vui lòng thêm ít nhất 1 sản phẩm vào đơn hàng.");
                OnGet();
                return Page();
            }

            // 1. Lưu thông tin chung vào bảng Order trước để lấy cái Mã Đơn Hàng (OrderId)
            var newOrder = new Order
            {
                AgentId = SelectedAgentId,
                OrderDate = DateTime.Now
            };
            _context.Orders.Add(newOrder);
            _context.SaveChanges();

            // 2. Dịch chuỗi JSON thành mảng các Sản phẩm
            var details = JsonSerializer.Deserialize<List<OrderDetailDto>>(OrderDetailsJson);

            // 3. Vòng lặp lưu từng món vào bảng OrderDetail
            if (details != null)
            {
                foreach (var d in details)
                {
                    var detail = new OrderDetail
                    {
                        OrderId = newOrder.OrderId,
                        ItemId = d.ItemId,
                        Quantity = d.Quantity,
                        UnitAmount = 0 // Chỗ này tùy yêu cầu, có thể để 0 hoặc móc giá từ Item ra
                    };
                    _context.OrderDetails.Add(detail);
                }
                _context.SaveChanges();
            }

            // Lưu xong thì đá về trang Danh sách Sản phẩm (hoặc có thể đá về trang In Báo Cáo sau)
            return RedirectToPage("/ItemPages/Index");
        }
    }

    // Một class nhỏ để "hứng" dữ liệu từ JavaScript gửi lên
    public class OrderDetailDto
    {
        public int ItemId { get; set; }
        public int Quantity { get; set; }
    }
}