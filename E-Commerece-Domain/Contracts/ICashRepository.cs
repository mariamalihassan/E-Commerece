using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Domain.Contracts
{
	public interface ICashRepository
	{
		Task<string?> GetAsync(string Cashkey);
		Task SetAsync(string Cashkey, string Cashvalue, TimeSpan timeSpan);
	}
}
