using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using GCRACHAS.Data.Context;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
	public AppDbContext CreateDbContext(string[] args)
	{
		var host = Host.CreateDefaultBuilder()
		   .ConfigureAppConfiguration((context, config) =>
		   {
			   // já inclui appsettings.json, env vars, etc automaticamente
		   })
		   .Build();

		var configuration = host.Services.GetService(typeof(Microsoft.Extensions.Configuration.IConfiguration))
			as Microsoft.Extensions.Configuration.IConfiguration;

		var connectionString = configuration!.GetConnectionString("DefaultConnection");

		var options = new DbContextOptionsBuilder<AppDbContext>()
			.UseSqlite(connectionString)
			.Options;

		return new AppDbContext(options);
	}
}
