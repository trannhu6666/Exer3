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
        Agent = await _context.Agents.ToListAsync();
    }
}
