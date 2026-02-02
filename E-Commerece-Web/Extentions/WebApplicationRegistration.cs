using E_Commerece_Domain.Contracts;
using E_Commerece_Presistance.Data.DBContexts;
using E_Commerece_Presistance.IdentityData.DbContext;
using Microsoft.EntityFrameworkCore;

namespace E_Commerece_Web.Extentions
{
	public static class WebApplicationRegistration
	{
		public static async Task< WebApplication> MigrateDatabaseAsync(this WebApplication app)
		{
			await using var scope = app.Services.CreateAsyncScope();
			var dbcontextservice = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
			var pendingmmigrations =await dbcontextservice.Database.GetPendingMigrationsAsync();
			if (dbcontextservice.Database.GetPendingMigrations().Any())
				await dbcontextservice.Database.MigrateAsync();
			return app;
		}
		public static async Task<WebApplication> MigrateIdentityDatabaseAsync(this WebApplication app)
		{
			await using var scope = app.Services.CreateAsyncScope();
			var dbcontextservice = scope.ServiceProvider.GetRequiredService<StoreIdentityDbContext>();
			var pendingmmigrations = await dbcontextservice.Database.GetPendingMigrationsAsync();
			if (dbcontextservice.Database.GetPendingMigrations().Any())
				await dbcontextservice.Database.MigrateAsync();
			return app;
		}

		public static async Task< WebApplication> SeedDataAsync(this WebApplication app)
		{
			await using var scope = app.Services.CreateAsyncScope();
			var dataInitializerservice = scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Default");
			await dataInitializerservice.InitializeAsync();
			return app;
		}
		public static async Task<WebApplication> SeedDataIdentityAsync(this WebApplication app)
		{
			await using var scope = app.Services.CreateAsyncScope();
			var dataInitializerservice = scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Identity");
			await dataInitializerservice.InitializeAsync();
			return app;
		}

	}
}
