using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrlShortenerApi.Models;

public class VisitLog
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("ShortUrl")]
    public int ShortUrlId { get; set; }
    public ShortUrl? ShortUrl { get; set; }

    public DateTime VisitedAt { get; set; } = DateTime.UtcNow;
    public string? IPAddress { get; set; }
    public string? UserAgent { get; set; }
}