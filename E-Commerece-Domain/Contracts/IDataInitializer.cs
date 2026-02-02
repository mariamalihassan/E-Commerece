using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Domain.Contracts
{
	public interface IDataInitializer
	{
		Task InitializeAsync();
	}
}
