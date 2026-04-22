using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaleManagementCore.Models;

namespace SaleManagementCore.Pages.AgentPages;

public class IndexModel : PageModel
{
    private readonly SaleManagementContext _context;

    public IndexModel(SaleManagementContext context)
    {
        _context = context;
    }

    public IList<Agent> Agent { get; set; } = default!;

    public async Task OnGetAsync()
    {
        // Mặc định nó chỉ là: Agent = await _context.Agents.ToListAsync();
        // Bạn sửa lại thành:
        Agent = await _context.Agents
            .Include(a => a.Orders) // Ép hệ thống phải lấy kèm danh sách đơn hàng
            .ToListAsync();
    }
}
