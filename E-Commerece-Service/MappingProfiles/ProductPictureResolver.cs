using AutoMapper;
using E_Commerece.Shared.ProductDTO;
using E_Commerece_Domain.Entities.ProductModule;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace E_Commerece_Service.MappingProfiles
{
	public class ProductPictureResolver : IValueResolver<Product, ProductDto, string>
	{
		private readonly IConfiguration _configuration;

		public ProductPictureResolver(IConfiguration configuration)
		{
			_configuration = configuration;
		}
		public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
		{
			if(string.IsNullOrEmpty(source.PictureUrl)) return string.Empty;

			if(source.PictureUrl.StartsWith("http"))
			
				return source.PictureUrl;
			var BaseUrl = _configuration.GetSection("URLs")["BaseUrl"];
			if (string.IsNullOrEmpty(BaseUrl)) return string.Empty;
			var PicUrl = $"{BaseUrl}/{source.PictureUrl}";
			return PicUrl;




		}
	}
}
