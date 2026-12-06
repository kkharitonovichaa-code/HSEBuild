using FileAnalysisService.Analysis;
using FileAnalysisService.Interfaces;
using FileAnalysisService.Services;
using FileAnalysisService.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// HttpClient для обращения к FileStoringService
builder.Services.AddHttpClient<BuildService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["StoreService:BaseUrl"]!);
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddScoped<IBuildChecker, ZipChecker>();
builder.Services.AddSingleton<IReportRepository, JsonReportRepository>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();

app.Run();