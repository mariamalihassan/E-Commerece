using AutoMapper;
using E_Commerece.Shared;
using E_Commerece.Shared.CommonResult;
using E_Commerece.Shared.ProductDTO;
using E_Commerece_Domain.Contracts;
using E_Commerece_Domain.Entities.ProductModule;
using E_Commerece_Service.Exceptions;
using E_Commerece_Service.Specfications;
using E_Commerece_ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Service
{
	public class ProductService : IProductService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}
		public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
		{
			var Brand = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
			return _mapper.Map<IEnumerable<BrandDto>>(Brand);
		}

		public async Task<PaginateResult<ProductDto>> GetAllProductAsync(ProductQueryParams queryParams)
		{
			var repo = _unitOfWork.GetRepository<Product, int>();
			var spec = new ProductWithTypeAndBrandSpecifications(queryParams);
			var Products = await repo.GetAllAsync(spec);
			var datatoreturn = _mapper.Map<IEnumerable<ProductDto>>(Products);
			var countofreturndata = datatoreturn.Count();
			var countSpec = new ProductCountSepcification(queryParams);
			var countofallproduct = await repo.CountAsync(countSpec);
			return new PaginateResult<ProductDto>(queryParams.PageIndex, countofreturndata, countofallproduct, datatoreturn);
		}

		public async Task<IEnumerable<TypeDto>> GetAllTypesAsync()
		{
			var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
			return _mapper.Map<IEnumerable<TypeDto>>(types);
		}

		public async Task<Result<ProductDto>> GetProductByIdAsync(int id)
		{
			var spec = new ProductWithTypeAndBrandSpecifications(id);
			var Product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec);
			if (Product == null)
				return Error.NotFound("productnotfound", $"product with id {id} not found");
			return _mapper.Map<ProductDto>(Product);
		}

	}
	}
