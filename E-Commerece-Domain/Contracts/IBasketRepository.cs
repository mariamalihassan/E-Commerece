using E_Commerece_Domain.Entities.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Domain.Contracts
{
	public interface IBasketRepository
	{
		Task<CustomerBasket?> GetBasketAsync(string basketId);
		Task<CustomerBasket> CreateorUpdateBasketAsync(CustomerBasket basket,TimeSpan timetolive =default);
		Task<bool> DeleteBasketAsync(string basketId);
	}
}
