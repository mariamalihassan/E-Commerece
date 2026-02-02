using AutoMapper;
using E_Commerece.Shared.ProductDTO;
using E_Commerece_Domain.Entities.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Service.MappingProfiles
{
	public class ProductProfile : Profile
	{
		public ProductProfile()
		{
			CreateMap<ProductBrand,BrandDto>();
			CreateMap<Product,ProductDto>()
				.ForMember(dest=>dest.ProductType,opt=>opt.MapFrom(src=>src.ProductType.Name))
				.ForMember(dest=>dest.ProductBrand,opt=>opt.MapFrom(src=>src.ProductBrand.Name))
				.ForMember(dest=>dest.PictureUrl,opt=>opt.MapFrom<ProductPictureResolver>());
			CreateMap<ProductType,TypeDto>()
			;
		}
	}
}
