using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is ArgumentException argEx)
        {
            _logger.LogWarning(argEx, "Validation error");
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Некорректные входные данные",
                Detail = "Проверьте правильность заполнения полей."
            }, cancellationToken);
            return true;
        }

        // Добавлена обработка ошибок БД (согласно Issue 8.4)
        if (exception is DbUpdateException dbEx)
        {
            _logger.LogWarning(dbEx, "Database update error");
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Ошибка базы данных",
                Detail = "Не удалось сохранить изменения. Возможно, указаны некорректные ссылки на связанные данные."
            }, cancellationToken);
            return true;
        }

        return false;
    }
}