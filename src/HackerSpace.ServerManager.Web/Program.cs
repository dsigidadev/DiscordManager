using HackerSpace.ServerManager.Web.Common;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddAuthDefinition();
builder.Services.AddSwaggerDefinition();
builder.Services.AddRateLimiterDefinition();
builder.Services.AddServicesDefinition(builder.Configuration);

var app = builder.Build();

app.Configure();
app.Run();

public partial class Program { }