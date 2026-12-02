using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class AssignRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "ID исполнителя должен быть больше 0")]
    public int AssigneeUserId { get; set; }
}