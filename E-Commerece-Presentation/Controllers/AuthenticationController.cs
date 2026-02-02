using E_Commerece.Shared.IdentiyDto;
using E_Commerece_ServiceAbstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Presentation.Controllers
{
	public class AuthenticationController : ApiBaseController
	{
		private readonly IAuthenticationService _authenticationService;

		public AuthenticationController(IAuthenticationService authenticationService)
		{
			_authenticationService = authenticationService;
		}

		[HttpPost("Login")]
		public async Task <ActionResult<UserDto>> Login(LoginDto loginDto)
		{
			var result =await _authenticationService.LoginAsync(loginDto);
			return HandleResult(result);

		}
		[HttpPost("Register")]
		public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
		{
			var result = await _authenticationService.RegisterAsync(registerDto);
			return HandleResult(result);

		}
		[HttpGet("emailexists")]
		public async Task<ActionResult<bool>> CheckEmailExists(string email)
		{
			var result = await _authenticationService.CheckEmailAsync(email);
			return Ok(result);
		}

		[Authorize]
		[HttpGet("GetCurrentUser")]
		public async Task<ActionResult<UserDto>> GetCurrentUser()
		{
			var email = User.FindFirstValue(ClaimTypes.Email);
			var result = await _authenticationService.GetUserByEmailAsync(email);
			return Ok(result);
		}

	}
}
