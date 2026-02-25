using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TinyUrl.Core.Services;
using Xunit;

namespace TinyUrl.Tests;

public class ProgramTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly Mock<IUrlService> _mockService = new Mock<IUrlService>();

    public ProgramTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.AddSingleton(_mockService.Object);
            });
        });
    }

    [Fact]
    public async Task RootRedirect_Returns302_WhenCodeExists()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        _mockService.Setup(s => s.NavigateUsingTinyUrl("goog")).Returns("https://google.com");

        var response = await client.GetAsync("/goog");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("https://google.com/", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task RootRedirect_Returns404_WhenCodeDoesNotExist()
    {
        var client = _factory.CreateClient();
        _mockService.Setup(s => s.NavigateUsingTinyUrl(It.IsAny<string>())).Returns((string)null!);

        var response = await client.GetAsync("/missing");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CorsPolicy_AllowsReactOrigin()
    {
        var client = _factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Options, "/api/url/shorten");
        request.Headers.Add("Origin", "http://localhost:5173");
        request.Headers.Add("Access-Control-Request-Method", "POST");

        var response = await client.SendAsync(request);

        Assert.True(response.Headers.Contains("Access-Control-Allow-Origin"));
        Assert.Equal("http://localhost:5173", response.Headers.GetValues("Access-Control-Allow-Origin").First());
    }
}