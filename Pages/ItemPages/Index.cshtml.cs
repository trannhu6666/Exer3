using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaleManagementCore.Models;

namespace SaleManagementCore.Pages.ItemPages;

public class IndexModel : PageModel
{
    private readonly SaleManagementContext _context;

    public IndexModel(SaleManagementContext context)
    {
        _context = context;
    }

    public IList<Item> Item { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Item = await _context.Items.ToListAsync();
    }
}
