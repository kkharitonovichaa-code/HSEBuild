var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("store", c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Services:Store"]!);
    c.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddHttpClient("analysis", c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Services:Analysis"]!);
    c.Timeout = TimeSpan.FromSeconds(20);
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();
app.Run();