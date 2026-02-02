using Microsoft.AspNetCore.Mvc;

namespace E_Commerece_Web.Factories
{
	public static class ApiResponseFactory
	{
		public static IActionResult GenerateApiValidationResponse(ActionContext actionContext)
		{
			var Errors = actionContext.ModelState
				.Where(e => e.Value.Errors.Count > 0).ToDictionary(x => x.Key, x => x.Value.Errors.Select(x => x.ErrorMessage
				).ToArray());
			var problem= new ProblemDetails
			{
				Title = "One or more validation errors occurred.",
				Status = StatusCodes.Status400BadRequest,
				Detail = "See the errors property for details.",
				Instance = actionContext.HttpContext.Request.Path
			};
			return new BadRequestObjectResult(problem);

		}
	}
}
