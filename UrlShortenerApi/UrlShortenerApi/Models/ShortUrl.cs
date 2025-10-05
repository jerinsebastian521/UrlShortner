namespace UrlShortenerApi.Models;

using System.ComponentModel.DataAnnotations;

public class ShortUrl
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string OriginalUrl { get; set; } = string.Empty;
    [Required]
    public string ShortCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int VisitCount { get; set; } = 0;
    public ICollection<VisitLog>? Visits { get; set; }
}
