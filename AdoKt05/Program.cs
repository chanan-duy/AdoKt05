using AdoKt05.Data;
using AdoKt05.Services;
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
			                  throw new InvalidOperationException("Connection string 'AppDbContext' not found."))
				.UseAsyncSeeding(async (context, _, ct) =>
				{
					var persistantGuidTestCategory = new Guid("00000000-0000-0000-0000-000000000002");
					var testCategory = await context.Set<CategoryEntity>()
						.FirstOrDefaultAsync(x => x.Id == persistantGuidTestCategory, ct);
					if (testCategory == null)
					{
						context.Set<CategoryEntity>()
							.Add(new CategoryEntity
							{
								Id = persistantGuidTestCategory,
								Name = "SomeCategory",
							});
					}

					var persistantGuidTestProduct = new Guid("00000000-0000-0000-0000-000000000001");
					var testProduct = await context.Set<ProductEntity>()
						.FirstOrDefaultAsync(x => x.Id == persistantGuidTestProduct, ct);
					if (testProduct == null)
					{
						context.Set<ProductEntity>()
							.Add(new ProductEntity
								{
									Id = persistantGuidTestProduct,
									Name = "NAMEIT",
									Price = 6_666,
									FkCategoryId = persistantGuidTestCategory,
								}
							);
					}

					await context.SaveChangesAsync(ct);
				});
		});

		builder.Services.AddScoped<IRepository<ProductEntity, Guid>, Repository<ProductEntity, Guid>>();
		builder.Services.AddScoped<IRepository<CategoryEntity, Guid>, Repository<CategoryEntity, Guid>>();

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

		app.MapControllers();

		await app.RunAsync();
	}
}
