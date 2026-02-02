using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Domain.Entities.BasketModule
{
	public class CustomerBasket
	{
		public string Id { get; set; } = default!;
		public List<BasketItem> Items { get; set; } = [];
	}
}
