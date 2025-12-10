using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages.Admin.Rankings;

[Authorize(Roles = "Admin")]
public class CreateModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public RankingEntry RankingEntry { get; set; } = new();

    public IActionResult OnGet() => Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        RankingEntry.LastUpdated = DateTime.UtcNow;
        context.Rankings.Add(RankingEntry);
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}



