using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages.Admin.Rankings;

[Authorize(Roles = "Admin")]
public class IndexModel(ApplicationDbContext context) : PageModel
{
    public IList<RankingEntry> RankingEntry { get; private set; } = [];

    public async Task OnGetAsync()
    {
        RankingEntry = await context.Rankings
            .OrderByDescending(r => r.Score)
            .ToListAsync();
    }
}



