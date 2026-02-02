using E_Commerece.Shared.BasketDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_ServiceAbstraction
{
	public interface IBasketService
	{
		Task<BasketDto> GetBasketAsync(string basketId);
		Task<BasketDto> UpdateBasketAsync(BasketDto basket);
		Task<bool> DeleteBasketAsync(string basketId);
	}
}
