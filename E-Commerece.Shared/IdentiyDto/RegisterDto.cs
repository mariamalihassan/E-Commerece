using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece.Shared.IdentiyDto
{
	public record RegisterDto ([EmailAddress]string Email,string DisplayName,string UserName,
		string Password,[Phone]string PhoneNumber);
	
}
