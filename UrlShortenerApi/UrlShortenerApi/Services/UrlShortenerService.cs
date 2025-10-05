namespace UrlShortenerApi.Services;

using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using UrlShortenerApi.Models;

public class UrlShortenerService
{
    private readonly AppDbContext _context;
    public UrlShortenerService(AppDbContext context)
    {
        _context = context;
    }

    public string GenerateShortCode(string url)
    {
        using var sha = SHA256.Create();
        var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(url + DateTime.UtcNow.Ticks));
        return Convert.ToBase64String(hash)
            .Replace("+", "")
            .Replace("/", "")
            .Substring(0, 6);
    }

    public async Task<ShortUrl> CreateShortUrlAsync(string longUrl)
    {
        var shortCode = GenerateShortCode(longUrl);
        var shortUrl = new ShortUrl { OriginalUrl = longUrl, ShortCode = shortCode };
        _context.ShortUrls.Add(shortUrl);
        await _context.SaveChangesAsync();
        return shortUrl;
    }

    public async Task<ShortUrl?> GetByCodeAsync(string code)
    {
        return await _context.ShortUrls.FirstOrDefaultAsync(x => x.ShortCode == code);
    }

    public async Task LogVisitAsync(ShortUrl shortUrl, string ip, string userAgent)
    {
        shortUrl.VisitCount++;
        _context.VisitLogs.Add(new VisitLog
        {
            ShortUrlId = shortUrl.Id,
            IPAddress = ip,
            UserAgent = userAgent
        });
        await _context.SaveChangesAsync();
    }
}
