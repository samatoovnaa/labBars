namespace backend.Models;

public class Status
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;   
    public string NameRu { get; set; } = string.Empty; 
    public int SortOrder { get; set; }
}