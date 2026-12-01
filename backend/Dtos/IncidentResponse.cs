namespace backend.Dtos;

public class IncidentResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int? AssigneeUserId { get; set; }
    public string? CategoryName { get; set; }
    public string? AssigneeName { get; set; }
}