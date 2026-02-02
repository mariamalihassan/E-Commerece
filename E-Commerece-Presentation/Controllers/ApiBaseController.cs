using E_Commerece.Shared.CommonResult;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerece_Presentation.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ApiBaseController : ControllerBase
	{
		protected IActionResult Handleresult (Result result)
		{
			if (result.IsSuccess)
				return NoContent();
			else
				return HandleProblem(result.Errors);
		}

		protected ActionResult<TValue> HandleResult<TValue> (Result<TValue> result)
		{
			if (result.IsSuccess)
				return Ok(result.Value);
			else
				return HandleProblem(result.Errors);
		}
		private ActionResult HandleProblem(IReadOnlyList<Error> errors)
		{
			// If No Errors Are Provided, Return 500 Error
			if(errors.Count ==0)
				return Problem(statusCode:StatusCodes.Status500InternalServerError,title:"an error occure");
			// If There's Only One Error, Handle It As A Single Error Problem
			if (errors.All(e=>e.Type== ErrorType.Validation))
			
				return ValidationProblem(errors);

			
			// If All Errors Are Validation Errors, Handle Them As Validation Problem

			return HandleSingleErrorProblem(errors[0]);
		}

		private ActionResult HandleSingleErrorProblem(Error error)
		{
			return Problem(
				title: error.Code,
				detail: error.Description,
				type: error.Type.ToString(),
				statusCode: MapErrorTypeToStatusCode(error.Type));
		}

		private static int MapErrorTypeToStatusCode(ErrorType errorType) => errorType switch
		{
			ErrorType.NotFound => StatusCodes.Status404NotFound,
			ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
			ErrorType.Forbidden => StatusCodes.Status403Forbidden,
			ErrorType.Validation => StatusCodes.Status400BadRequest,
			ErrorType.InvalidCredintials => StatusCodes.Status401Unauthorized,
			ErrorType.Failure => StatusCodes.Status500InternalServerError,
			_ => StatusCodes.Status500InternalServerError
		};

		private ActionResult ValidationProblem(IReadOnlyList<Error> errors)
		{
			var modelState = new ModelStateDictionary();
			foreach (var error in errors)
			{
				modelState.AddModelError(error.Code, error.Description);
			}
			return ValidationProblem(modelState);
		}
	}
}
