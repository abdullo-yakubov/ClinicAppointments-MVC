using ClinicAppointments.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Web.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext ctx)
    {
        try { await _next(ctx); }
        catch (NotFoundException ex)
        {
            await Write(ctx, StatusCodes.Status404NotFound, "Не найдено", ex.Message);
        }
        catch (ForbiddenException ex)
        {
            await Write(ctx, StatusCodes.Status403Forbidden, "Доступ запрещён", ex.Message);
        }
        catch (DomainException ex)
        {
            await Write(ctx, StatusCodes.Status400BadRequest, "Нарушение бизнес-правила", ex.Message);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "Unhandled exception");
            await Write(ctx, StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера", "Повторите попытку позже.");
        }
    }

    private static async Task Write(HttpContext ctx, int status, string title, string detail)
    {
        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "application/problem+json";
        await ctx.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = ctx.Request.Path
        });
    }
}
