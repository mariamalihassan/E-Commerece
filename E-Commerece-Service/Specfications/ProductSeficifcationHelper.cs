using E_Commerece.Shared;
using E_Commerece_Domain.Entities.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Service.Specfications
{
	public class ProductSeficifcationHelper
	{
		public static Expression<Func<Product, bool>> GetProductCreiriria(ProductQueryParams queryParams)
		{
			return P => (!queryParams.BrandId.HasValue || P.BrandId == queryParams.BrandId.Value)
		&& (!queryParams.TypeId.HasValue || P.TypeId == queryParams.TypeId.Value) && (string.IsNullOrEmpty(queryParams.Search) || P.Name.ToLower().Contains(queryParams.Search.ToLower()));
	
		}
	}
}
