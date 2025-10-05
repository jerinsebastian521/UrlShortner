namespace UrlShortenerApi.Controllers;

using Microsoft.AspNetCore.Mvc;
using UrlShortenerApi.Services;

[ApiController]
[Route("api/[controller]")]
public class UrlController : ControllerBase
{
    private readonly UrlShortenerService _service;

    public UrlController(UrlShortenerService service)
    {
        _service = service;
    }

    [HttpPost("shorten")]
    public async Task<IActionResult> Shorten([FromBody] string longUrl)
    {
        var shortUrl = await _service.CreateShortUrlAsync(longUrl);
        var baseUrl = $"{Request.Scheme}://{Request.Host}/";
        return Ok(new { shortUrl = baseUrl + shortUrl.ShortCode });
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> RedirectToOriginal(string code)
    {
        var shortUrl = await _service.GetByCodeAsync(code);
        if (shortUrl == null) return NotFound();

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userAgent = Request.Headers["User-Agent"].ToString();

        await _service.LogVisitAsync(shortUrl, ip, userAgent);
        return Redirect(shortUrl.OriginalUrl);
    }

    [HttpGet("{code}/stats")]
    public async Task<IActionResult> GetStats(string code)
    {
        var url = await _service.GetByCodeAsync(code);
        if (url == null) return NotFound();

        return Ok(new
        {
            originalUrl = url.OriginalUrl,
            createdAt = url.CreatedAt,
            totalVisits = url.VisitCount
        });
    }
}
