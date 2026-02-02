using AutoMapper;
using E_Commerece.Shared.BasketDtos;
using E_Commerece_Domain.Contracts;
using E_Commerece_Domain.Entities.BasketModule;
using E_Commerece_Service.Exceptions;
using E_Commerece_ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Service
{
	public class BasketService : IBasketService
	{
		private readonly IBasketRepository _basketRepository;
		private readonly IMapper _mapper;

		public BasketService(IBasketRepository basketRepository ,IMapper mapper)
		{
			_basketRepository = basketRepository;
			_mapper = mapper;
		}
		public async Task<bool> DeleteBasketAsync(string basketId)=>await _basketRepository.DeleteBasketAsync(basketId);


		public async Task<BasketDto> GetBasketAsync(string basketId)
		{
			var basket=await _basketRepository.GetBasketAsync(basketId);
			if (basket is null)
				throw new BasketNotFoundException(basketId);
			return _mapper.Map<CustomerBasket, BasketDto>(basket!);
		}

		public async Task<BasketDto> UpdateBasketAsync(BasketDto basket)
		{
			var customerbasket = _mapper.Map<BasketDto,CustomerBasket>(basket);
			var updatedBasket =await _basketRepository.CreateorUpdateBasketAsync(customerbasket);
			return  _mapper.Map<CustomerBasket, BasketDto>(updatedBasket);

		}
	}
}
