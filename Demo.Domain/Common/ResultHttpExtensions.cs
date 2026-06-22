using Demo.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Domain.Common;

public static class ResultHttpExtensions
{
    public static ActionResult<Result<T>> ToActionResult<T>(this Result<T> result)
    {
        return new ObjectResult(result) { StatusCode = MapStatusCode(result) };
    }

    public static ActionResult<Result<T>> ToCreatedResult<T>(
        this Result<T> result,
        ControllerBase controller,
        string actionName,
        object routeValues)
    {
        if (!result.IsSuccess)
        {
            return result.ToActionResult();
        }

        return controller.CreatedAtAction(actionName, routeValues, result);
    }

    private static int MapStatusCode<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return StatusCodes.Status200OK;
        }

        return result.Type switch
        {
            EnumRespType.NotFound => StatusCodes.Status404NotFound,
            EnumRespType.DuplicateRecord => StatusCodes.Status409Conflict,
            EnumRespType.ValidationError => StatusCodes.Status400BadRequest,
            EnumRespType.BadRequest => StatusCodes.Status400BadRequest,
            EnumRespType.InvalidData => StatusCodes.Status400BadRequest,
            EnumRespType.SystemError => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        };
    }
}
