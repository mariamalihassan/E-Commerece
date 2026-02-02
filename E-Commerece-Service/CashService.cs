using E_Commerece_Domain.Contracts;
using E_Commerece_ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerece_Service
{
	public class CashService : ICashService
	{
		private readonly ICashRepository _cashRepository;

		public CashService(ICashRepository cashRepository)
		{
			_cashRepository = cashRepository;
		}
		public async Task<string?> GetAsync(string cashKey)
		{
			return await _cashRepository.GetAsync(cashKey);
		}

		public async Task SetAsync(string cashKey, object cashValue, TimeSpan timeSpan)
		{
			var value=JsonSerializer.Serialize(cashValue);
		await	_cashRepository.SetAsync(cashKey, value, timeSpan);

		}
	}
}
