using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class StatusRequest
{
    [Required(ErrorMessage = "Статус обязателен")]
    [AllowedValues("New", "InProgress", "Closed", "Cancelled", ErrorMessage = "Недопустимый статус")]
    public string Status { get; set; } = string.Empty;
}