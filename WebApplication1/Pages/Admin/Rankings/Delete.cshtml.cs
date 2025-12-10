using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages.Admin.Rankings;

[Authorize(Roles = "Admin")]
public class DeleteModel(ApplicationDbContext context) : PageModel
{
    public RankingEntry RankingEntry { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var entry = await context.Rankings.FindAsync(id);
        if (entry is null)
        {
            return NotFound();
        }

        RankingEntry = entry;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var entry = await context.Rankings.FindAsync(id);
        if (entry is null)
        {
            return RedirectToPage("./Index");
        }

        context.Rankings.Remove(entry);
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}



