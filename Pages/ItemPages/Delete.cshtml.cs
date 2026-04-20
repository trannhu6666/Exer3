using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaleManagementCore.Models;

namespace SaleManagementCore.Pages.ItemPages;

public class DeleteModel : PageModel
{
    private readonly SaleManagementContext _context;

    public DeleteModel(SaleManagementContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var item = await _context.Items
    .Include(i => i.OrderDetails)
    .FirstOrDefaultAsync(i => i.ItemId == id);

        if (item != null)
        {
            _context.OrderDetails.RemoveRange(item.OrderDetails);
            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
