using E_Commerece.Shared.CommonResult;
using E_Commerece.Shared.IdentiyDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_ServiceAbstraction
{
	public interface IAuthenticationService
	{
		Task<Result<UserDto>> LoginAsync(LoginDto loginDto);

		Task<Result<UserDto>> RegisterAsync(RegisterDto registerDTO);

		Task<bool> CheckEmailAsync(string email);

		Task<Result<UserDto>> GetUserByEmailAsync(string email);



	}
}
