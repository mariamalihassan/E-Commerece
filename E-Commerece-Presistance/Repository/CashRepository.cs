using E_Commerece_Domain.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Presistance.Repository
{
	public class CashRepository : ICashRepository
	{
		private readonly IDatabase _database;
		public CashRepository(IConnectionMultiplexer connection)
		{
			_database = connection.GetDatabase();
		}
		public async Task<string?> GetAsync(string Cashkey)
		{
			var cashvalue=await _database.StringGetAsync(Cashkey);
			return cashvalue.IsNullOrEmpty ? null :cashvalue.ToString();
		}

		public async Task SetAsync(string Cashkey, string Cashvalue, TimeSpan timeSpan)
		{
			await _database.StringSetAsync(Cashkey, Cashvalue, timeSpan);
		}
	}
}
