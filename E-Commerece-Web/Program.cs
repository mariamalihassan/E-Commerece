
using E_Commerece_Domain.Contracts;
using E_Commerece_Domain.Entities.IdentityModule;
using E_Commerece_Presistance.Data.DataSeed;
using E_Commerece_Presistance.Data.DBContexts;
using E_Commerece_Presistance.IdentityData.DataSeed;
using E_Commerece_Presistance.IdentityData.DbContext;
using E_Commerece_Presistance.Repository;
using E_Commerece_Service;
using E_Commerece_Service.MappingProfiles;
using E_Commerece_ServiceAbstraction;
using E_Commerece_Web.CustomMiddleware;
using E_Commerece_Web.Extentions;
using E_Commerece_Web.Factories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;


namespace E_Commerece_Web
{
	public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
				options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
			});
            builder.Services.AddKeyedScoped<IDataInitializer,DataInitializer>("Default");
			builder.Services.AddKeyedScoped<IDataInitializer, IdentityDataIntializer>("Identity");

			builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddAutoMapper(typeof(ServicesAssemplyReferences).Assembly);


			builder.Services.AddTransient<ProductPictureResolver>();
			builder.Services.AddScoped<IProductService,ProductService>();
            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection"));
            });
			builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddScoped<IBasketService, BasketService>();
            builder.Services.AddScoped<ICashRepository, CashRepository>();
			builder.Services.AddScoped<ICashService, CashService>();
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = ApiResponseFactory.GenerateApiValidationResponse;
            });
			builder.Services.AddDbContext<StoreIdentityDbContext>(option =>
			{
				option.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
			});
            builder.Services.AddIdentityCore<ApplicationUser>().AddRoles<IdentityRole>().AddEntityFrameworkStores<StoreIdentityDbContext>();
			builder.Services.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
			})
.AddJwtBearer(options =>
{
	options.SaveToken = true;
	options.TokenValidationParameters = new TokenValidationParameters()
	{
		ValidateIssuer = true,
		ValidIssuer = builder.Configuration["JWTOptions:Issure"],
		ValidateAudience = true,
		ValidAudience = builder.Configuration["JWTOptions:Audience"],
		ValidateLifetime = true,
		IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWTOptions:SecretKey"]))
	};
});
			var app = builder.Build();
            #region dataSeed
           await app.MigrateDatabaseAsync();
            await app.MigrateIdentityDatabaseAsync();
			await app.SeedDataAsync();
            await app.SeedDataIdentityAsync();


            #endregion

           
            app.UseMiddleware<ExceptionHandlerMiddleware>();
			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
			app.UseAuthentication();
			app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
