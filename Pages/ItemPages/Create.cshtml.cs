using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaleManagementCore.Models;

namespace SaleManagementCore.Pages.ItemPages;

public class CreateModel : PageModel
{
    private readonly SaleManagementContext _context;

    public CreateModel(SaleManagementContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Item Item { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Items.Add(Item);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
