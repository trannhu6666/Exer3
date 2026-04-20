using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaleManagementCore.Models;

namespace SaleManagementCore.Pages.AgentPages;

public class DeleteModel : PageModel
{
    private readonly SaleManagementContext _context;

    public DeleteModel(SaleManagementContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Agent Agent { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var agent = await _context.Agents.FirstOrDefaultAsync(m => m.AgentId == id);
        if (agent is null)
        {
            return NotFound();
        }
        else
        {
            Agent = agent;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        var orders = await _context.Orders
    .Where(o => o.AgentId == id)
    .Include(o => o.OrderDetails)
    .ToListAsync();

        foreach (var order in orders)
        {
            _context.OrderDetails.RemoveRange(order.OrderDetails);
        }

        _context.Orders.RemoveRange(orders);
        _context.Agents.Remove(Agent);

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
