using AutoMapper;
using E_Commerece.Shared.BasketDtos;
using E_Commerece_Domain.Entities.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Service.MappingProfiles
{
	public class BasketProfile : Profile
	{
		public BasketProfile()
		{
			CreateMap<CustomerBasket, BasketDto>().ReverseMap();

			CreateMap<BasketItem, BasketItemDto>().ReverseMap();
		}
	}
}
