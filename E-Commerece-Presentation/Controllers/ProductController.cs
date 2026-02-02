using E_Commerece.Shared;
using E_Commerece.Shared.ProductDTO;
using E_Commerece_Presentation.Attributes;
using E_Commerece_ServiceAbstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Presentation.Controllers
{

	public class ProductController : ApiBaseController
	{
		private readonly IProductService _productService;

		public ProductController(IProductService productService)
		{
			_productService = productService;
		}

		[HttpGet]
		[RedisCash]
		[Authorize]
		public async Task<ActionResult<PaginateResult<ProductDto>>> GetAllProduct([FromQuery]ProductQueryParams queryParams)
		{
			var product=await _productService.GetAllProductAsync(queryParams);
			return Ok(product);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<ProductDto>> GetProductById(int id)
		{
			
			var product = await _productService.GetProductByIdAsync(id);
			
			return  HandleResult<ProductDto>(product);
		}

		[HttpGet("brands")]
		public async Task<ActionResult<IEnumerable<BrandDto>>> GetAllBrands()
		{
			var brands = await _productService.GetAllBrandsAsync();
			return Ok(brands);
		}
		[HttpGet("types")]
		public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypes()
		{
			var types = await _productService.GetAllTypesAsync();
			return Ok(types);
		}
	}
}
