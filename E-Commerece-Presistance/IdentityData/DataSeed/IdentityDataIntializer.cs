using E_Commerece_Domain.Contracts;
using E_Commerece_Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Presistance.IdentityData.DataSeed
{
	public class IdentityDataIntializer : IDataInitializer
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly RoleManager<IdentityRole> _roleManager;
		private readonly ILogger<IdentityDataIntializer> _logger;

		public IdentityDataIntializer(UserManager<ApplicationUser> userManager,
			RoleManager<IdentityRole> roleManager,
			ILogger<IdentityDataIntializer> logger)
		{
			_userManager = userManager;
			_roleManager = roleManager;
			_logger = logger;
		}

		public async Task InitializeAsync()
		{
			try
			{
				if (!_roleManager.Roles.Any())
				{
					await _roleManager.CreateAsync(new IdentityRole { Name = "Admin" });
					await _roleManager.CreateAsync(new IdentityRole { Name = "SuperAdmin" });
				}

				if (!_userManager.Users.Any())
				{
					var user01 = new ApplicationUser
					{
						DisplayName = "Mohamed Tarek",
						UserName = "MohamedTarek",
						Email = "MohamedTarek@gmail.com",
						PhoneNumber = "01123456789"
					};

					var user02 = new ApplicationUser
					{
						DisplayName = "Salma Tarek",
						UserName = "SalmaTarek",
						Email = "SalmaTarek@gmail.com",
						PhoneNumber = "01123456787"
					};

					await _userManager.CreateAsync(user01, "Password123!");
					await _userManager.CreateAsync(user02, "Password123!");

					await _userManager.AddToRoleAsync(user01, "Admin");
					await _userManager.AddToRoleAsync(user02, "SuperAdmin");
				}
			}
			catch (Exception ex)
			{
				_logger.LogError($"Error while identity seed{ex.Message}");
			}
		
	}
}
}
