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

        public SelectList AgentList { get; set; } = default!;
        public SelectList ItemList { get; set; } = default!;

        [BindProperty]
        public int SelectedAgentId { get; set; }

        [BindProperty]
        public string OrderDetailsJson { get; set; } = default!;

        public void OnGet()
        {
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

            // 1. Tạo Đơn hàng mới
            var newOrder = new Order
            {
                AgentId = SelectedAgentId,
                OrderDate = DateTime.Now
            };
            _context.Orders.Add(newOrder);
            _context.SaveChanges();

            // 2. Dịch chuỗi JSON có chứa Giá Tiền từ giao diện gửi lên
            var details = JsonSerializer.Deserialize<List<OrderDetailDto>>(OrderDetailsJson);

            if (details != null)
            {
                foreach (var d in details)
                {
                    var detail = new OrderDetail
                    {
                        OrderId = newOrder.OrderId,
                        ItemId = d.ItemId,
                        Quantity = d.Quantity,
                        UnitAmount = d.UnitAmount // Lấy giá tiền người dùng nhập lưu vào DB
                    };
                    _context.OrderDetails.Add(detail);
                }
                _context.SaveChanges();
            }

            // Lưu xong thì chuyển thẳng sang trang IN BÁO CÁO của đơn hàng này luôn
            return RedirectToPage("/Orders/Print", new { id = newOrder.OrderId });
        }
    }

    // Class hứng dữ liệu (Đã thêm UnitAmount)
    public class OrderDetailDto
    {
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitAmount { get; set; } // Thêm cột Giá Tiền
    }
}