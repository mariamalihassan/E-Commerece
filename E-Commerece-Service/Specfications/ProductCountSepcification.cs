using E_Commerece.Shared;
using E_Commerece_Domain.Entities.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Service.Specfications
{
	public class ProductCountSepcification : BaseSpecifications<Product,int>
	{
		public ProductCountSepcification(ProductQueryParams queryParams) : base(ProductSeficifcationHelper.GetProductCreiriria(queryParams))
		{
			
		}
	}
}
