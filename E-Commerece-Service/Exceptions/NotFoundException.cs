using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Service.Exceptions
{
	public abstract class NotFoundException(string message) : Exception(message)
	{
	}
	public sealed class ProductNotFoundException(int productId)
		: NotFoundException($"Product with id {productId} was not found.")
	{
	}
	public sealed class BasketNotFoundException(string basketId)
		: NotFoundException($"Basket with id {basketId} was not found.")
	{
	}
}
