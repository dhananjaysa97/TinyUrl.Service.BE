using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TinyUrl.Core.Models;
using TinyUrl.Core.Services;
using TinyUrl.Tool.Controllers;
using Xunit;

namespace TinyUrl.Tests.Controllers;

public class UrlControllerTests
{
    private readonly Mock<IUrlService> _mockService;
    private readonly UrlController _controller;

    public UrlControllerTests()
    {
        _mockService = new Mock<IUrlService>();
        _controller = new UrlController(_mockService.Object);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Scheme = "http";
        httpContext.Request.Host = new HostString("localhost:5000");

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    [Fact]
    public async Task Create_ReturnsOk_OnSuccess()
    {
        var request = new CreateUrlRequest("https://google.com", "goog");
        var mapping = new UrlMapping("https://google.com", "goog")
        {
            CreatedAt = DateTime.UtcNow
        };

        _mockService.Setup(s => s.CreateAsync(request.LongUrl, request.customCode))
            .ReturnsAsync(mapping);

        var result = await _controller.Create(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task Create_ReturnsConflict_OnDuplicateCode()
    {
        var request = new CreateUrlRequest("https://test.com", "exists");
        _mockService.Setup(s => s.CreateAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ThrowsAsync(new InvalidOperationException("Code already in use"));

        var result = await _controller.Create(request);

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public void GetStatsByTiny_ReturnsCount()
    {
        _mockService.Setup(s => s.StatsByShortUrl("abc")).Returns(5);

        var result = _controller.GetStatsByTiny("abc");

        var okResult = Assert.IsType<OkObjectResult>(result);
        var clicks = okResult.Value?.GetType().GetProperty("clicks")?.GetValue(okResult.Value);
        Assert.Equal(5, clicks);
    }

    [Fact]
    public void Delete_ReturnsNoContent_OnSuccess()
    {
        _mockService.Setup(s => s.DeleteByShortUrl("abc")).Returns(true);

        var result = _controller.Delete("abc");

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void GetUrlDetails_ReturnsDetails_WhenFound()
    {
        var mapping = new UrlMapping("https://test.com", "abc")
        {
            CreatedAt = DateTime.UtcNow
        };
        _mockService.Setup(s => s.GetUrlDetails("abc")).Returns(mapping);

        var result = _controller.GetUrlDetails("abc");

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public void GetUrlDetails_ReturnsNotFound_WhenMissing()
    {
        _mockService.Setup(s => s.GetUrlDetails(It.IsAny<string>())).Returns((UrlMapping)null!);

        var result = _controller.GetUrlDetails("none");

        Assert.IsType<NotFoundResult>(result);
    }
}