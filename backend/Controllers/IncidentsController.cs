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
            return BadRequest(new ProblemDetails
            {
                Title = "Некорректные входные данные",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateIncident failed; categoryId={CategoryId}", request.CategoryId);
            return Problem(statusCode: 500, title: "Внутренняя ошибка сервера");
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
            return BadRequest(new ProblemDetails
            {
                Title = "Некорректные входные данные",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Assign forbidden; incidentId={Id}, assigneeUserId={AssigneeUserId}",
                id, request.AssigneeUserId);
            return Conflict(new { detail = ex.Message });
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
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { detail = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { detail = ex.Message });
        }
    }
}