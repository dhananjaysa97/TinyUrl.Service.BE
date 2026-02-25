using TinyUrl.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<IUrlService, InMemoryUrlService>();

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173") 
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();
app.UseCors("ReactPolicy");
app.MapControllers();

app.MapGet("/{code}", (string code, IUrlService svc) => 
    {
        var longUrl = svc.NavigateUsingTinyUrl(code);
        return longUrl != null ? Results.Redirect(longUrl) : Results.NotFound();
});

app.Run();

