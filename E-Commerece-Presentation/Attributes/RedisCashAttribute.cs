using E_Commerece_ServiceAbstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Presentation.Attributes
{
	public class RedisCashAttribute : ActionFilterAttribute
	{
		private readonly int _durationInMinutes;
		public RedisCashAttribute(int DurationInMintes =5)
		{
			_durationInMinutes = DurationInMintes;
		}
		public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
		{
			var caheservice = context.HttpContext.RequestServices.GetRequiredService<ICashService>();
			var cashkey = Createcashkey(context.HttpContext.Request);
			var cahcvalue =await caheservice.GetAsync(cashkey);
			if (cahcvalue is not null)
			{
				context.Result =new ContentResult
				{
					Content = cahcvalue,
					ContentType = "application/json",
					StatusCode = StatusCodes.Status200OK
				};
				return;
			}
			var executedcontext = await next.Invoke();
			if (executedcontext.Result is OkObjectResult okObjectResult)
			{
				await caheservice.SetAsync(cashkey, okObjectResult.Value, TimeSpan.FromMinutes(_durationInMinutes));
			}

		}
		private string Createcashkey(HttpRequest request)
		{
			StringBuilder key = new StringBuilder();
			key.Append(request.Path);
			foreach( var item in request.Query.OrderBy(x => x.Key))
			
				key.Append($"|{item.Key}-{item.Value}");
			return key.ToString();

		}
	}
}
