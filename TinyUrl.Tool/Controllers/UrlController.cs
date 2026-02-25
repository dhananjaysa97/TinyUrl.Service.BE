using Microsoft.AspNetCore.Mvc;
using TinyUrl.Core.Models;
using TinyUrl.Core.Services;

namespace TinyUrl.Tool.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UrlController(IUrlService urlService) : ControllerBase 
{
    [HttpPost("shorten")]
    public async Task<IActionResult> Create([FromBody] CreateUrlRequest request)
    {
        try
        {
            UrlMapping mapping = await urlService.CreateAsync(request.LongUrl, request.customCode);
            var fullTinyUrl = $"{Request.Scheme}://{Request.Host}/{mapping.ShortCode}";
            return Ok(new
            {
                tinyUrlCode = mapping.ShortCode,
                tinyUrl = fullTinyUrl,
                createdAt = mapping.CreatedAt,
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new {message = ex.Message});
        }
    }

    [HttpGet("{code}/stats-by-tiny")]
    public IActionResult GetStatsByTiny(string code)
    {
        var count = urlService.StatsByShortUrl(code);
        return Ok(new {clicks = count});
    }

    [HttpGet("stats-by-long")]
    public IActionResult GetStatsByLong([FromQuery] string longUrl)
    {
        var count = urlService.StatsByLongUrl(longUrl);
        return Ok(new { clicks = count });
    }

    [HttpDelete("{code}")]
    public IActionResult Delete(string code)
    {
        var success = urlService.DeleteByShortUrl(code);
        return success ? NoContent() : NotFound();
    }

    [HttpGet("{code}/details")]
    public IActionResult GetUrlDetails(string code)
    {
        var mapping = urlService.GetUrlDetails(code);
        if(mapping == null) return NotFound();

        return Ok(new
        {
            longUrl = mapping.LongUrl,
            createdAt = mapping.CreatedAt,
            clicks = mapping.ClickCount
        });
    }

}

public record CreateUrlRequest(string LongUrl, string? customCode);
