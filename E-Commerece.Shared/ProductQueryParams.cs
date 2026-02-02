using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece.Shared
{
	public class ProductQueryParams
	{
		public int? BrandId { get; set; }
		public int? TypeId { get; set; }
		public string? Search { get; set; }
		public ProductSortingOptions Sort { get; set; }
		private int _pageIndex = 1;
		public int PageIndex 
		{
			get
			{
				return _pageIndex;
			}

			set
			{
				_pageIndex = (value < 1) ? 1 : value;
			} 
		}
		private const int maxPageSize = 10;
		private const int Defaultpagesize = 5;

		private int _pageSize = Defaultpagesize;
		public int PageSize 
		{
			get
			{
				return _pageSize;
			}
			set
			{
				if(value<=0)
					_pageSize = Defaultpagesize;
				else if (value > maxPageSize)
					_pageSize = maxPageSize;
				else
					_pageSize = value;
			}
		}
	}
}
