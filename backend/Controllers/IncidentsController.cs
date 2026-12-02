using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace backend.Controllers;

[ApiController]
[Route("api/incidents")]
public class IncidentsController : ControllerBase
{
    private readonly IIncidentService _service;
    private readonly ILogger<IncidentsController> _logger;

    public IncidentsController(IIncidentService service, ILogger<IncidentsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [Authorize(Roles = "Dispatcher")]
    [HttpPost]
    public IActionResult Create([FromBody] CreateIncidentRequest request)
    {
        try
        {
            // Достаем ID автора из токена (JWT)
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userId = int.Parse(userIdStr ?? "0");

            // Передаем userId в сервис
            var result = _service.Create(request, userId);
            
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "CreateIncident validation failed; categoryId={CategoryId}", request.CategoryId);
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Некорректные входные данные",
                detail: "Проверьте правильность заполнения полей.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateIncident failed; categoryId={CategoryId}", request.CategoryId);
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Внутренняя ошибка сервера",
                detail: "Произошла внутренняя ошибка. Попробуйте позже.");
        }
    }

    [Authorize]
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var result = _service.GetById(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [Authorize(Roles = "Dispatcher")]
    [HttpPatch("{id:int}/assignee")]
    public IActionResult Assign(int id, [FromBody] AssignRequest request)
    {
        try
        {
            var result = _service.Assign(id, request);
            if (result == null) return NotFound();
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Assign validation failed; incidentId={Id}, assigneeUserId={AssigneeUserId}",
                id, request.AssigneeUserId);
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Некорректные входные данные",
                detail: "Проверьте правильность заполнения полей.");
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Assign forbidden; incidentId={Id}, assigneeUserId={AssigneeUserId}",
                id, request.AssigneeUserId);
            // Заменили анонимный тип на безопасный Problem
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Конфликт",
                detail: "Не удалось назначить исполнителя из-за конфликта данных.");
        }
    }

    [Authorize]
    [HttpPatch("{id:int}/status")]
    public IActionResult ChangeStatus(int id, [FromBody] StatusRequest request)
    {
        try
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = int.Parse(userIdStr ?? "0");

            var result = _service.ChangeStatus(id, request, userId, role);
            if (result == null) return NotFound();
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            // Добавили логгирование (полезно для аудита безопасности)
            _logger.LogWarning(ex, "ChangeStatus unauthorized; incidentId={Id}, userId={UserId}", id, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "ChangeStatus conflict; incidentId={Id}", id);
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Конфликт",
                detail: "Невозможно изменить статус из-за текущего состояния инцидента.");
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "ChangeStatus validation failed; incidentId={Id}", id);
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Некорректные входные данные",
                detail: "Некорректный запрос на изменение статуса.");
        }
    }
}