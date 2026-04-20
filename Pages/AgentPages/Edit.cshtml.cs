using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaleManagementCore.Models;

namespace SaleManagementCore.Pages.AgentPages;

public class EditModel : PageModel
{
    private readonly SaleManagementContext _context;

    public EditModel(SaleManagementContext context)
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
        Agent = agent;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Agent).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AgentExists(Agent.AgentId))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool AgentExists(int id)
    {
        return _context.Agents.Any(e => e.AgentId == id);
    }
}
