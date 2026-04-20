using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaleManagementCore.Models;

namespace SaleManagementCore.Pages.AgentPages;

public class DetailsModel : PageModel
{
    private readonly SaleManagementContext _context;
    public DetailsModel(SaleManagementContext context)
    {
        _context = context;
    }

    public Agent Agent { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var agent = await _context.Agents
            .FirstOrDefaultAsync(m => m.AgentId == id);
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
}
