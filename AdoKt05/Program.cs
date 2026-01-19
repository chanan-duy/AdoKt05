using AdoKt05.Api;
using AdoKt05.Data;
using Microsoft.EntityFrameworkCore;

namespace AdoKt05;

public abstract class Program
{
	public static async Task Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		builder.Services.AddAuthorization();

		builder.Services.AddOpenApi();

		builder.Services.AddDbContext<AppDbContext>(options =>
		{
			options.UseSqlite(builder.Configuration.GetConnectionString("AppDbContext") ??
			                  throw new InvalidOperationException("Connection string 'AppDbContext' not found."));
		});

		var app = builder.Build();

		if (app.Environment.IsDevelopment())
		{
			app.MapOpenApi();

			using var scope = app.Services.CreateScope();
			var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

			await dbContext.Database.EnsureCreatedAsync();
		}

		app.UseHttpsRedirection();

		app.UseAuthorization();

		app.MapGroup("api").MapApi();

		await app.RunAsync();
	}
}
