using GCRACHAS.Api;
using GCRACHAS.BO;
using GCRACHAS.BO.Interfaces;
using GCRACHAS.Data.Context;
using GCRACHAS.Repository;
using GCRACHAS.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Reflection;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDependencyInjection();

builder.Services.AddEndpointsApiExplorer();

//Variaveis de deploy
var assembly = Assembly.GetExecutingAssembly();
var version = assembly.GetName().Version?.ToString() ?? "1.0.0";
var buildDate = new FileInfo(assembly.Location).LastWriteTime.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
var environment = builder.Environment.EnvironmentName;

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = $"SGC API - Ambiente [{environment}]",
        Description = "Criador: Valdelei Junior Braga | Data: 27/02/2026",
        Version = $"{version}.{buildDate}"
    });
});
// No Program.cs (antes de builder.Build())
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://localhost:54587")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});






var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    context.Database.Migrate();
}


app.Run();
