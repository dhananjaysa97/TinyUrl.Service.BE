using System;
using System.Collections.Generic;
using System.Text;
using TinyUrl.Core.Models;

namespace TinyUrl.Core.Services;

public interface IUrlService
{
    Task<UrlMapping> CreateAsync(string longUrl, string? customCode = null);
    bool DeleteByShortUrl(string shortUrl);
    // bool DeleteByLongUrl(string longUrl);

    int StatsByShortUrl(string shortUrl);
    int StatsByLongUrl(string longUrl);

    string? NavigateUsingTinyUrl(string shortUrl);

    UrlMapping? GetUrlDetails(string shortUrl);

    IEnumerable<UrlMapping> All();

}
