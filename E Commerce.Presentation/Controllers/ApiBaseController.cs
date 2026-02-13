using E_Commerce.Shared.CommonResult;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace E_Commerce.Presentation.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class ApiBaseController : ControllerBase
{
    protected IActionResult HandleResult(Result result)
    {
        if(result.IsSuccess) return NoContent();
        else return HandleProblem(result.Errors);
    }

    protected ActionResult<TValue> HandleResult<TValue>(Result<TValue> result)
    {
        if(result.IsSuccess) return Ok(result.Value);
        else return HandleProblem(result.Errors);
    }

    private ActionResult HandleProblem(IReadOnlyList<Error> errors)
    {
        if(errors.Count ==0)
            return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "An unexpected error occurred.");
        if(errors.All(e=>e.Type==ErrorType.validation))
            return HandleValidationProblem(errors);
        return HandleSingleErrorProblem(errors[0]);
    }

    private ActionResult HandleSingleErrorProblem(Error error)
    {
        return Problem(
            title: error.Code,
            detail: error.Description,
            type: error.Type.ToString(),
            statusCode: MapErrorTypeToStatusCode(error.Type)
        );
    }
    private static int MapErrorTypeToStatusCode(ErrorType errorType)
    {
        return errorType switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.validation => StatusCodes.Status400BadRequest,
            ErrorType.Failuer => StatusCodes.Status500InternalServerError,
            ErrorType.InvalidCredential => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status500InternalServerError
        };
    }

    private ActionResult HandleValidationProblem(IReadOnlyList<Error> errors)
    {
        var modelState = new ModelStateDictionary();
        foreach (var error in errors)
        {
            modelState.AddModelError(error.Code, error.Description);
        }
        return ValidationProblem(modelState);
    }
}
