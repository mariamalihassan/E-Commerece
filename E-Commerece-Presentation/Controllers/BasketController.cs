using E_Commerece.Shared.BasketDtos;
using E_Commerece_ServiceAbstraction;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Presentation.Controllers
{

	public class BasketController :ApiBaseController
	{
		private readonly IBasketService _basketService;

		public BasketController(
			IBasketService basketService)
		{
			_basketService = basketService;
		}

		[HttpGet]
		public async Task<ActionResult<BasketDto>> GetBasket(string id)
		{
			var basket = await _basketService.GetBasketAsync(id);
			return Ok(basket);
		}
		[HttpPost]
		public async Task<ActionResult<BasketDto>> CreateorUpdateBasket([FromBody] BasketDto basketDto)
		{
			var basket = await _basketService.UpdateBasketAsync(basketDto);
			return Ok(basket);
		}
		[HttpDelete("{id}")]
		public async Task<ActionResult> DeleteBasket(string id)
		{
			var result = await _basketService.DeleteBasketAsync(id);
			
				return Ok(result);
			
		}


	}
}
