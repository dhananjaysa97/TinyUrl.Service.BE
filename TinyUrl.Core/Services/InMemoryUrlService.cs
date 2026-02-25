using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;

using TinyUrl.Core.Models;

namespace TinyUrl.Core.Services;

public class InMemoryUrlService : IUrlService
{
    private readonly ILogger<InMemoryUrlService> _logger;
    private readonly ConcurrentDictionary<string, UrlMapping> _urls = new();

    private const string Chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private readonly Random _random = new();

    public InMemoryUrlService(ILogger<InMemoryUrlService> logger)
    {
        _logger = logger;
    }

    public async Task<UrlMapping> CreateAsync(string longUrl, string? customCode = null)
    {
        string code = string.IsNullOrWhiteSpace(customCode) 
            ? GenerateCode() : customCode;

        UrlMapping mapping = new UrlMapping(longUrl, code);
        _logger.LogInformation("Attempting to create short link for: {LongUrl}", longUrl);
        if (_urls.TryAdd(code, mapping))
        {
            _logger.LogInformation("Successfully created code: {Code}", mapping.ShortCode);
            return mapping;
        }
        else
        {
            throw new InvalidOperationException("Short code exists!"); 
        }
    }

    public bool DeleteByShortUrl(string shortUrl)
    {
        return _urls.TryRemove(shortUrl, out _);
    }

    public int StatsByShortUrl(string shortUrl)
    {
        if (_urls.TryGetValue(shortUrl, out var mapping))
        {
            return mapping.ClickCount;
        }

        return 0;
    }

    public int StatsByLongUrl(string longUrl)
    {
        return _urls.Values.Where(x => x.LongUrl == longUrl).Sum(x => x.ClickCount);
    }

    public string? NavigateUsingTinyUrl(string shortUrl)
    {
        if (_urls.TryGetValue(shortUrl, out var mapping))
        {
            mapping.IncrementClicks();
            return mapping.LongUrl;
        }

        return null;
    }

    public UrlMapping? GetUrlDetails(string shortUrl)
    {
        return _urls.TryGetValue(shortUrl, out var mapping) ? mapping : null;
    }

    public IEnumerable<UrlMapping> All()
    {
        return _urls.Values.OrderByDescending(i => i.CreatedAt);
    }

    private string GenerateCode()
    {
        while(true)
        {
            var code = new string(
                Enumerable.Repeat(Chars, 6)
                .Select(s => s[_random.Next(s.Length)])
                .ToArray()
                );

            if(!_urls.ContainsKey(code)) return code;
        }
    }
}
