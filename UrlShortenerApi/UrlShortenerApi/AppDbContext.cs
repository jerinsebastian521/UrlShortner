namespace UrlShortenerApi;

using Microsoft.EntityFrameworkCore;
using UrlShortenerApi.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ShortUrl> ShortUrls => Set<ShortUrl>();
    public DbSet<VisitLog> VisitLogs => Set<VisitLog>();
}
