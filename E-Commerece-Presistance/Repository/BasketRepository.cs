using E_Commerece_Domain.Contracts;
using E_Commerece_Domain.Entities.BasketModule;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerece_Presistance.Repository
{
	public class BasketRepository : IBasketRepository
	{
		private readonly IDatabase _database;
		public BasketRepository(IConnectionMultiplexer connection)
		{
			_database = connection.GetDatabase();

		}
		public async Task<CustomerBasket> CreateorUpdateBasketAsync(CustomerBasket basket, TimeSpan timetolive = default)
		{


			var jsonBasket = JsonSerializer.Serialize(basket);
			var isCreatedOrUpdated = await _database.StringSetAsync(basket.Id, jsonBasket,
				timetolive == default ? TimeSpan.FromDays(7) : timetolive);

			if (isCreatedOrUpdated)
			{
				return await GetBasketAsync(basket.Id)!;
			}
			else
			{
				return null;
			}
		}

		public async Task<bool> DeleteBasketAsync(string basketId)=> await _database.KeyDeleteAsync(basketId);


		public async Task<CustomerBasket?> GetBasketAsync(string basketId)
		{
			var basket =await _database.StringGetAsync(basketId);
			if (basket.IsNullOrEmpty)
			{
				return null;
			}else
			{
				return JsonSerializer.Deserialize<CustomerBasket>(basket!);
			}
		}
	}
}
