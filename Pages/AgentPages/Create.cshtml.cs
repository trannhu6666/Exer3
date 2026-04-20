using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaleManagementCore.Models;
using SaleManagementCore.Models;

namespace SaleManagementCore.Pages.AgentPages;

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
    public Agent Agent { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Agents.Add(Agent);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
