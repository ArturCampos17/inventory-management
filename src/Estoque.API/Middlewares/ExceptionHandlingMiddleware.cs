using System.Net;
using Estoque.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace Estoque.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (BusinessRuleException ex)
        {
            await doWriteResponse(context, HttpStatusCode.BadRequest,
                ApiResponse<object>.doFailure(ex.Errors, "Validation failed"));
        }
        catch (NotFoundException ex)
        {
            await doWriteResponse(context, HttpStatusCode.NotFound,
                ApiResponse<object>.doFailure(new List<string>(), ex.Message));
        }
        catch (DbUpdateConcurrencyException)
        {
            await doWriteResponse(context, HttpStatusCode.Conflict,
                ApiResponse<object>.doFailure(new List<string>(), "The record was modified by another request. Please reload and try again"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await doWriteResponse(context, HttpStatusCode.InternalServerError,
                ApiResponse<object>.doFailure(new List<string>(), "An unexpected error occurred"));
        }
    }

    private static async Task doWriteResponse(HttpContext context, HttpStatusCode statusCode, ApiResponse<object> response)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsJsonAsync(response);
    }
}
