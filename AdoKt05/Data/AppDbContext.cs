using Microsoft.EntityFrameworkCore;

namespace AdoKt05.Data;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{
	}
}
