using E_Commerece.Shared;
using E_Commerece.Shared.CommonResult;
using E_Commerece.Shared.ProductDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_ServiceAbstraction
{
	public interface IProductService
	{
		Task<PaginateResult<ProductDto>> GetAllProductAsync(ProductQueryParams queryParams);

		Task<Result<ProductDto>> GetProductByIdAsync(int id);

		Task<IEnumerable<BrandDto>> GetAllBrandsAsync();

		Task<IEnumerable<TypeDto>> GetAllTypesAsync();
	}
}
