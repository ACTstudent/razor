using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class RankingEntry
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Region { get; set; } = "Global";

    [Required, StringLength(50)]
    public string Category { get; set; } = "Server";

    [Required, StringLength(50)]
    public string Tier { get; set; } = "Bronze";

    [Range(0, 5000)]
    public int Score { get; set; }

    [StringLength(50)]
    public string Mode { get; set; } = "General";

    [StringLength(200)]
    public string? Notes { get; set; }

    [Display(Name = "Last Updated")]
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}



