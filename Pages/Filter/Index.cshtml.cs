using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SaleManagementCore.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SaleManagementCore.Pages.Filter
{
    public class IndexModel : PageModel
    {
        private readonly SaleManagementContext _context;

        public IndexModel(SaleManagementContext context)
        {
            _context = context;
        }

        // 1. Thêm " = default!;" để trị lỗi Non-nullable property
        public SelectList AgentList { get; set; } = default!;
        public SelectList ItemList { get; set; } = default!;
        public IList<OrderDetail> FilteredResults { get; set; } = default!;
        public Dictionary<string, int> BestItems { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public int? SearchAgentId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? SearchItemId { get; set; }

        public async Task OnGetAsync()
        {
            AgentList = new SelectList(_context.Agents, "AgentId", "AgentName");
            ItemList = new SelectList(_context.Items, "ItemId", "ItemName");

            // 2. Trị lỗi "Nullable value type may be null" bằng dấu ??
            BestItems = await _context.OrderDetails
                .Where(od => od.Item != null && od.Quantity != null)
                .GroupBy(od => od.Item!.ItemName) // Thêm dấu ! để trị lỗi Dereference
                .Select(g => new
                {
                    ItemName = g.Key ?? "N/A",
                    TotalSold = g.Sum(od => od.Quantity ?? 0)
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(3)
                .ToDictionaryAsync(x => x.ItemName, x => x.TotalSold);

            var query = _context.OrderDetails
                .Include(od => od.Order)
                    .ThenInclude(o => o.Agent)
                .Include(od => od.Item)
                .AsQueryable();

            if (SearchAgentId.HasValue)
            {
                query = query.Where(od => od.Order!.AgentId == SearchAgentId.Value);
            }

            if (SearchItemId.HasValue)
            {
                query = query.Where(od => od.ItemId == SearchItemId.Value);
            }

            FilteredResults = await query
                .OrderByDescending(od => od.Order!.OrderDate)
                .ToListAsync();
        }
    }
}