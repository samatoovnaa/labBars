using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class IncidentService : IIncidentService
{
    private readonly AppDbContext _context;

    private static readonly Dictionary<string, string[]> AllowedTransitions = new()
    {
        ["New"] = new[] { "InProgress", "Closed", "Cancelled" },
        ["InProgress"] = new[] { "Closed", "Cancelled" },
        ["Closed"] = Array.Empty<string>(),
        ["Cancelled"] = Array.Empty<string>()
    };

    public IncidentService(AppDbContext context)
    {
        _context = context;
    }

    public IncidentResponse Create(CreateIncidentRequest request, int createdByUserId)
    {
        if (!_context.Categories.Any(c => c.Id == request.CategoryId))
            throw new ArgumentException($"Категория {request.CategoryId} не существует");

        var incident = new Incident
        {
            Number = $"INC-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
            Title = request.Title,
            Description = request.Description,
            CategoryId = request.CategoryId,
            StatusId = 1,
            CreatedByUserId = createdByUserId,
            AssigneeUserId = null
        };
        
        _context.Incidents.Add(incident);
        _context.SaveChanges();
        
        return MapToResponse(incident);
    }

    public IEnumerable<IncidentResponse> GetAll()
    {
        return _context.Incidents
            .Include(i => i.Category)  
            .Include(i => i.Assignee)  
            .Include(i => i.Status)
            .ToList() 
            .Select(i => new IncidentResponse
            {
                Id = i.Id,
                Number = i.Number,
                Title = i.Title,
                Description = i.Description,
                Status = i.Status != null ? i.Status.Code : "Unknown",
                CategoryId = i.CategoryId,
                AssigneeUserId = i.AssigneeUserId,
                CategoryName = i.Category != null ? i.Category.Name : "—",
                AssigneeName = i.Assignee != null ? i.Assignee.Name : "Не назначен"
            });
    }

    public IncidentResponse? GetById(int id)
    {
        var incident = _context.Incidents
            .Include(i => i.Status)
            .Include(i => i.Category)
            .Include(i => i.Assignee)
            .FirstOrDefault(i => i.Id == id);
            
        return incident == null ? null : MapToResponse(incident);
    }

    public IncidentResponse? Assign(int id, AssignRequest request)
    {
        var incident = _context.Incidents
            .Include(i => i.Status)
            .Include(i => i.Category)
            .Include(i => i.Assignee)
            .FirstOrDefault(i => i.Id == id);
            
        if (incident == null) return null;

        if (incident.Status != null && (incident.Status.Code == "Closed" || incident.Status.Code == "Cancelled"))
        {
            throw new InvalidOperationException("Нельзя назначить исполнителя на закрытый или отменённый инцидент");
        }

        var assignee = _context.Employees
            .Include(e => e.Role)
            .FirstOrDefault(e => e.Id == request.AssigneeUserId);
        
        if (assignee == null || assignee.Role == null || assignee.Role.Code != "Engineer")
        {
            throw new ArgumentException("Назначить на инцидент можно только сотрудника с ролью Engineer.");
        }

        incident.AssigneeUserId = request.AssigneeUserId;
        _context.SaveChanges();
        return MapToResponse(incident);
    }

    public IncidentResponse? ChangeStatus(int id, StatusRequest request, int userId, string? role)
    {
        var incident = _context.Incidents
            .Include(i => i.Status)
            .Include(i => i.Category)
            .Include(i => i.Assignee)
            .FirstOrDefault(i => i.Id == id);
            
        if (incident == null) return null;

        if (role != "Dispatcher" && incident.AssigneeUserId != userId)
        {
            throw new UnauthorizedAccessException("Вы не можете менять чужой инцидент");
        }

        var targetStatus = _context.Statuses.FirstOrDefault(s => s.Code == request.Status);
        if (targetStatus == null)
            throw new ArgumentException("Недопустимый статус.");

        if (incident.Status == null)
            throw new InvalidOperationException("У инцидента не задан статус");

        if (!AllowedTransitions.TryGetValue(incident.Status.Code, out var allowedNextStatuses) || 
            !allowedNextStatuses.Contains(request.Status))
        {
            throw new InvalidOperationException($"Переход {incident.Status.Code} → {request.Status} запрещён");
        }

        if (request.Status == "InProgress" && incident.AssigneeUserId == null)
            throw new InvalidOperationException("Нельзя перевести в работу без исполнителя.");

        incident.StatusId = targetStatus.Id;
        _context.SaveChanges();
        return MapToResponse(incident);
    }

    private static IncidentResponse MapToResponse(Incident i)
    {
        return new IncidentResponse
        {
            Id = i.Id,
            Number = i.Number,
            Title = i.Title,
            Description = i.Description,
            Status = i.Status != null ? i.Status.Code : "Unknown",
            CategoryId = i.CategoryId,
            AssigneeUserId = i.AssigneeUserId
        };
    }
}