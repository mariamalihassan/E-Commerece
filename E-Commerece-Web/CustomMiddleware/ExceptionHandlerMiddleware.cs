using E_Commerece_Service.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerece_Web.CustomMiddleware
{
	public class ExceptionHandlerMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<ExceptionHandlerMiddleware> _logger;

		public ExceptionHandlerMiddleware(RequestDelegate next,ILogger<ExceptionHandlerMiddleware> logger)
		{
			_next = next;
			_logger = logger;
		}
		public async Task InvokeAsync(HttpContext httpContext)
		{
			try
			{
				await _next.Invoke(httpContext);
				await HandleNotFoundAsync(httpContext);

			}
			catch (Exception ex)
			{
				_logger.LogError(ex,"something went wrong");
				httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

				var problem = new ProblemDetails()
				{
					Title = "Error while Processs HTTP",
					Detail = ex.Message,
					Instance = httpContext.Request.Path,
					Status = ex switch
					{
						NotFoundException => StatusCodes.Status404NotFound,
						_ => StatusCodes.Status500InternalServerError
					}

				};
				httpContext.Response.StatusCode=problem.Status.Value;
				await httpContext.Response.WriteAsJsonAsync(problem);


			}
		}
		public async Task HandleNotFoundAsync(HttpContext httpContext)
		{
			if(httpContext.Response.StatusCode == StatusCodes.Status404NotFound && !httpContext.Response.HasStarted)
			{
				var problem = new ProblemDetails()
				{
					Title = "resource not found",
					Detail = $"the resource {httpContext.Request.Path} is not found",
					Status = StatusCodes.Status404NotFound,
					Instance = httpContext.Request.Path
				};
				await httpContext.Response.WriteAsJsonAsync(problem);
			}

		}
	}
}
