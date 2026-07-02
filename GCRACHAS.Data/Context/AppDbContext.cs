using GCRACHAS.Model;
using Microsoft.EntityFrameworkCore;

namespace GCRACHAS.Data.Context;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options)
		: base(options) { }
	public DbSet<Usuario> Usuario { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
	 base.OnModelCreating(modelBuilder);
	}
}
