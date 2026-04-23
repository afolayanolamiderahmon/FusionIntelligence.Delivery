using System.Net;
using System.Text.Json;
using FusionIntelligence.Delivery.Domain.Exceptions;

namespace FusionIntelligence.Delivery.Api.Middleware;


public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (EntityNotFoundException ex)
        {
            await WriteProblem(ctx, HttpStatusCode.NotFound, "Not Found", ex.Message);
        }
        catch (InvalidStatusTransitionException ex)
        {
            await WriteProblem(ctx, HttpStatusCode.Conflict, "Invalid Status Transition", ex.Message);
        }
        catch (InvalidAssignmentException ex)
        {
            await WriteProblem(ctx, HttpStatusCode.Conflict, "Invalid Assignment", ex.Message);
        }
        catch (ArgumentException ex)
        {
           
            await WriteProblem(ctx, HttpStatusCode.BadRequest, "Invalid Request", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception while processing {Path}", ctx.Request.Path);
            await WriteProblem(ctx, HttpStatusCode.InternalServerError,
                "Internal Server Error", "An unexpected error occurred.");
        }
    }

    private static Task WriteProblem(HttpContext ctx, HttpStatusCode status, string title, string detail)
    {
        if (ctx.Response.HasStarted) return Task.CompletedTask;

        ctx.Response.Clear();
        ctx.Response.StatusCode = (int)status;
        ctx.Response.ContentType = "application/problem+json";

        var problem = new
        {
            type = $"https://httpstatuses.io/{(int)status}",
            title,
            status = (int)status,
            detail,
            traceId = ctx.TraceIdentifier
        };

        return ctx.Response.WriteAsync(JsonSerializer.Serialize(problem, JsonOpts));
    }
}
