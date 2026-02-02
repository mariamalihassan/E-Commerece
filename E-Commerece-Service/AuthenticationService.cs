using E_Commerece.Shared.CommonResult;
using E_Commerece.Shared.IdentiyDto;
using E_Commerece_Domain.Entities.IdentityModule;
using E_Commerece_ServiceAbstraction;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Service
{
	public class AuthenticationService : IAuthenticationService
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly IConfiguration _configuration;

		public AuthenticationService(UserManager<ApplicationUser> userManager,
			IConfiguration configuration )
		{
			_userManager = userManager;
		_configuration = configuration;
		}

		public async Task<bool> CheckEmailAsync(string email)
		{
			var User = await _userManager.FindByNameAsync( email );
			return User != null;

		}

		public async Task<Result<UserDto>> GetUserByEmailAsync(string email)
		{
			var User = await _userManager.FindByEmailAsync( email );
			if (User is null) 
				return Error.NotFound("User.notfound", $"No user with email {email} is found");
			return new UserDto(User.Email, User.DisplayName, await CreateTokenAsync(User));
		}

		public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto)
		{
			var user = await _userManager.FindByEmailAsync(loginDto.Email);

			if (user is null)
				return Error.InvalidCredintials(code: "User.InvalidCredentials");

			var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);

			if (!isPasswordValid)
				return Error.InvalidCredintials(code: "User.InvalidCredentials");
			var token = await CreateTokenAsync(user);

			return new UserDto(user.Email!, user.DisplayName, token);
		}

		public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDTO)
		{
			var user = new ApplicationUser()
			{
				Email = registerDTO.Email,
				DisplayName = registerDTO.DisplayName,
				PhoneNumber = registerDTO.PhoneNumber,
				UserName = registerDTO.UserName
			};

			var identityResult = await _userManager.CreateAsync(user, registerDTO.Password);

			if (identityResult.Succeeded)
			{
				var token = await CreateTokenAsync(user);

				return new UserDto(user.Email, user.DisplayName, token);
			}

			return identityResult.Errors.Select(e => Error.Validation(e.Code, e.Description)).ToList();
		}

		private async Task<string> CreateTokenAsync(ApplicationUser user)
		{
			// Token [Issuer, Audience, Claims, Expires, SigningCredentials]

			var claims = new List<Claim>
	{
		new Claim(JwtRegisteredClaimNames.Email, user.Email),
		new Claim(JwtRegisteredClaimNames.Name, user.UserName),
	};

			var roles = await _userManager.GetRolesAsync(user);
			foreach (var role in roles)
			{
				claims.Add(new Claim(ClaimTypes.Role, role));
			}

			var secretKey = _configuration["JWTOptions:SecretKey"];
			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
			var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			var token = new JwtSecurityToken(
				issuer: _configuration["JWTOptions:Issure"],
				audience: _configuration["JWTOptions:Audience"],
				expires: DateTime.UtcNow.AddHours(1),
				claims: claims,
				signingCredentials: cred
			);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}
