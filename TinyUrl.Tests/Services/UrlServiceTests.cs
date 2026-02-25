using Microsoft.Extensions.Logging.Abstractions;
using TinyUrl.Core.Services;

namespace TinyUrl.Tests.Services;

public class UrlServiceTests
{
    private InMemoryUrlService CreateService()
    {
        return new InMemoryUrlService(new NullLogger<InMemoryUrlService>());
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnValidMapping_WhenInputIsCorrect()
    {
        var service = CreateService();
        string longUrl = "https://www.google.com";

        var result = await service.CreateAsync(longUrl, null);

        Assert.NotNull(result);
        Assert.Equal(longUrl, result.LongUrl);
        Assert.Equal(6, result.ShortCode.Length);
    }

    [Fact]
    public async Task NavigateUsingTinyUrl_ShouldIncrementClickCount()
    {
        var service = CreateService();
        string code = "click-test";
        await service.CreateAsync("https://test.com", code);

        service.NavigateUsingTinyUrl(code);
        service.NavigateUsingTinyUrl(code);

        var clicks = service.StatsByShortUrl(code);
        Assert.Equal(2, clicks);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_IfCustomCodeAlreadyExists()
    {
        var service = CreateService();
        string custom = "duplicate";
        await service.CreateAsync("https://url1.com", custom);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await service.CreateAsync("https://url2.com", custom));

        Assert.Equal("Short code exists!", exception.Message);
    }

    [Fact]
    public async Task StatsByLongUrl_ShouldSumClicksFromMultipleShortCodes()
    {
        var service = CreateService();
        string longUrl = "https://shared.com";

        await service.CreateAsync(longUrl, "link1");
        await service.CreateAsync(longUrl, "link2");

        service.NavigateUsingTinyUrl("link1"); 
        service.NavigateUsingTinyUrl("link2"); 
        service.NavigateUsingTinyUrl("link2"); 

        var totalClicks = service.StatsByLongUrl(longUrl);
        Assert.Equal(3, totalClicks);
    }

    [Fact]
    public async Task DeleteByShortUrl_ShouldRemoveFromDictionary()
    {
        var service = CreateService();
        string code = "to-delete";
        await service.CreateAsync("https://delete.com", code);

        var deleteResult = service.DeleteByShortUrl(code);
        var details = service.GetUrlDetails(code);

        Assert.True(deleteResult);
        Assert.Null(details);
    }
}