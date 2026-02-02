using E_Commerece.Shared;
using E_Commerece_Domain.Entities.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Service.Specfications
{
	public class ProductWithTypeAndBrandSpecifications : BaseSpecifications<Product,int>
	{
		public ProductWithTypeAndBrandSpecifications(int id) : base(p=>p.Id==id)
		{
			AddInclude(p => p.ProductBrand);
			AddInclude(p => p.ProductType);
		}
		public ProductWithTypeAndBrandSpecifications(ProductQueryParams queryParams) : base(ProductSeficifcationHelper.GetProductCreiriria(queryParams))
		{
			AddInclude(p => p.ProductBrand);
			AddInclude(p => p.ProductType);
			switch (queryParams.Sort)
			{
				case ProductSortingOptions.NameAsc:
					AddOrderBy(p => p.Name);
					break;
				case ProductSortingOptions.NameDesc:
					AddOrderByDescending(p => p.Name);
					break;
				case ProductSortingOptions.PriceAsc:
					AddOrderBy(p => p.Price);
					break;
				case ProductSortingOptions.PriceDesc:
					AddOrderByDescending(p => p.Price);
					break;
				default:
					AddOrderBy(p => p.Id);
					break;
			}
			ApplyPagination(queryParams.PageSize,queryParams.PageIndex);
		}
	}
}
