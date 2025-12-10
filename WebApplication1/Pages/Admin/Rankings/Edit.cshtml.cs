using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages.Admin.Rankings;

[Authorize(Roles = "Admin")]
public class EditModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public RankingEntry RankingEntry { get; set; } = new();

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

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var entry = await context.Rankings.FirstOrDefaultAsync(r => r.Id == RankingEntry.Id);
        if (entry is null)
        {
            return NotFound();
        }

        entry.Name = RankingEntry.Name;
        entry.Category = RankingEntry.Category;
        entry.Region = RankingEntry.Region;
        entry.Mode = RankingEntry.Mode;
        entry.Tier = RankingEntry.Tier;
        entry.Score = RankingEntry.Score;
        entry.Notes = RankingEntry.Notes;
        entry.LastUpdated = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}



