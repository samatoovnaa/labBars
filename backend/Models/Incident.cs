namespace backend.Models;

public class Incident
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "New";
    public DateTime CreatedAt { get; set; }

    public int CategoryId { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }

    public Category? Category { get; set; }
    public Employee? CreatedBy { get; set; }
    public Employee? Assignee { get; set; }
}