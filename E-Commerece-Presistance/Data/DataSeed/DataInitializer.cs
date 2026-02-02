using E_Commerece_Domain.Contracts;
using E_Commerece_Domain.Entities;
using E_Commerece_Domain.Entities.ProductModule;
using E_Commerece_Presistance.Data.DBContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerece_Presistance.Data.DataSeed
{
	public class DataInitializer : IDataInitializer
	{
		private readonly StoreDbContext _dbContext;

		public DataInitializer(StoreDbContext dbContext)
		{
			_dbContext = dbContext;
		}
		public async Task InitializeAsync()
		{
			try
			{
				var HasProducts =await _dbContext.products.AnyAsync();
				var HasBrands =await _dbContext.productBrands.AnyAsync();
				var HasTypes =await _dbContext.productTypes.AnyAsync();
				if (HasProducts && HasBrands && HasTypes) return;

			if(!HasBrands)
			{
				await SeedDataFromJsoon<ProductBrand, int>("brands.json", _dbContext.productBrands);
			

			}
				if (!HasTypes)
				{
				await	SeedDataFromJsoon<ProductType, int>("types.json", _dbContext.productTypes);
				await	_dbContext.SaveChangesAsync();
				}
				if (!HasProducts)
				{
					await SeedDataFromJsoon<Product, int>("products.json", _dbContext.products);
					await _dbContext.SaveChangesAsync();
				}


			}
			catch(Exception ex) 
			{
				Console.WriteLine($"Data Seeding Faild:{ex}");
				
			}
		}

		private async Task SeedDataFromJsoon<T, Tkey>(string filename, DbSet<T> dbset) where T : BaseEntity<Tkey>
		{

			var Filepath = @"..\E-Commerece-Presistance\Data\DataSeed\JsonFiles\" + filename;
			if (!File.Exists(Filepath)) throw new FileNotFoundException($"File {filename} is not found");
			try
			{
				using var dataStream=File.OpenRead(Filepath);
				var data=await JsonSerializer.DeserializeAsync<List<T>>(dataStream,new JsonSerializerOptions()
				{
					PropertyNameCaseInsensitive = true
				});
				if(data is not null)
				{
				await	dbset.AddRangeAsync(data);
				}
			}
			catch(Exception ex)
			{
				Console.WriteLine($"Error while Reading  Json File :{ex}");

			}
			
		}
	}
}
