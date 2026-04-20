using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaleManagementCore.Models;

namespace SaleManagementCore.Pages.ItemPages;

public class DetailsModel : PageModel
{
    private readonly SaleManagementContext _context;
    public DetailsModel(SaleManagementContext context)
    {
        _context = context;
    }

    public Item Item { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var item = await _context.Items.FirstOrDefaultAsync(m => m.ItemId == id);
        if (item is null)
        {
            return NotFound();
        }
        else
        {
            Item = item;
        }

        return Page();
    }
}
