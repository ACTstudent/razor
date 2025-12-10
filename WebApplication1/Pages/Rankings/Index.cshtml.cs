using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages.Rankings;

public class IndexModel(ApplicationDbContext context) : PageModel
{
    public IList<RankingEntry> Rankings { get; private set; } = [];
    public List<string> Modes { get; private set; } = [];

    [FromQuery(Name = "q")]
    public string? Query { get; set; }

    [FromQuery(Name = "mode")]
    public string? Mode { get; set; }

    public async Task OnGetAsync()
    {
        Modes = await context.Rankings
            .Select(r => r.Mode)
            .Distinct()
            .OrderBy(m => m)
            .ToListAsync();

        var query = context.Rankings.AsQueryable();

        if (!string.IsNullOrWhiteSpace(Query))
        {
            var term = Query.Trim();
            query = query.Where(r => r.Name.Contains(term) || r.Region.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(Mode))
        {
            query = query.Where(r => r.Mode == Mode);
        }

        Rankings = await query
            .OrderByDescending(r => r.Score)
            .ThenBy(r => r.Name)
            .ToListAsync();
    }
}



